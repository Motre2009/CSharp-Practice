const USER_STORAGE_KEY = "pushNotificationsUser";

const registerForm = document.getElementById("register-form");
const registerButton = registerForm.querySelector('button[type="submit"]');
const nameInput = document.getElementById("name");
const emailInput = document.getElementById("email");
const userInfo = document.getElementById("user-info");
const subscribeButton = document.getElementById("subscribe-button");
const subscribeStatus = document.getElementById("subscribe-status");
const titleInput = document.getElementById("title");
const bodyInput = document.getElementById("body");
const urlInput = document.getElementById("url");
const sendUserButton = document.getElementById("send-user-button");
const sendAllButton = document.getElementById("send-all-button");
const sendStatus = document.getElementById("send-status");

let currentUser = null;
let subscribing = false;
let sending = false;

function setStatus(element, message, type = "") {
  element.textContent = message;
  element.className = type ? `status ${type}` : "status";
}

function getErrorMessage(data, fallback) {
  if (data && data.errors && typeof data.errors === "object") {
    const messages = Object.values(data.errors).flat().filter(Boolean);
    if (messages.length > 0) {
      return messages.join(" ");
    }
  }

  if (data && typeof data.error === "string") {
    return data.error;
  }

  return fallback;
}

async function readJson(response) {
  try {
    return await response.json();
  } catch {
    return null;
  }
}

function updateUserUi() {
  if (!currentUser) {
    setStatus(userInfo, "Користувач ще не зареєстрований.");
    subscribeButton.disabled = true;
    sendUserButton.disabled = true;
    return;
  }

  setStatus(userInfo, `Поточний користувач: #${currentUser.id} — ${currentUser.name} (${currentUser.email})`, "success");
  subscribeButton.disabled = subscribing;
  sendUserButton.disabled = subscribing || sending;
}

function urlBase64ToUint8Array(value) {
  const padding = "=".repeat((4 - (value.length % 4)) % 4);
  const base64 = (value + padding).replace(/-/g, "+").replace(/_/g, "/");
  const rawData = atob(base64);
  const output = new Uint8Array(rawData.length);

  for (let index = 0; index < rawData.length; index++) {
    output[index] = rawData.charCodeAt(index);
  }

  return output;
}

function sameBytes(first, second) {
  if (first.length !== second.length) {
    return false;
  }

  return first.every((value, index) => value === second[index]);
}

function loadSavedUser() {
  try {
    const saved = JSON.parse(localStorage.getItem(USER_STORAGE_KEY));
    if (saved && Number.isInteger(saved.id) && typeof saved.name === "string" && typeof saved.email === "string") {
      currentUser = saved;
    }
  } catch {
    localStorage.removeItem(USER_STORAGE_KEY);
  }
}

registerForm.addEventListener("submit", async (event) => {
  event.preventDefault();

  const name = nameInput.value.trim();
  const email = emailInput.value.trim();
  if (!name || !email) {
    setStatus(userInfo, "Заповніть ім'я та email.", "error");
    return;
  }

  registerButton.disabled = true;
  try {
    const response = await fetch("/api/users", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ name, email })
    });
    const data = await readJson(response);

    if (!response.ok) {
      setStatus(userInfo, getErrorMessage(data, "Не вдалося зареєструвати користувача."), "error");
      return;
    }

    currentUser = { id: data.id, name: data.name, email: data.email };
    localStorage.setItem(USER_STORAGE_KEY, JSON.stringify(currentUser));
    registerForm.reset();
    updateUserUi();
  } catch {
    setStatus(userInfo, "Помилка мережі. Перевірте, чи запущений сервер.", "error");
  } finally {
    registerButton.disabled = false;
  }
});

subscribeButton.addEventListener("click", async () => {
  if (!currentUser) {
    setStatus(subscribeStatus, "Спочатку зареєструйтеся.", "error");
    return;
  }

  if (!("serviceWorker" in navigator) || !("PushManager" in window) || !("Notification" in window)) {
    setStatus(subscribeStatus, "Цей браузер не підтримує Web Push.", "error");
    return;
  }

  subscribing = true;
  updateUserUi();

  try {
    const permission = await Notification.requestPermission();
    if (permission !== "granted") {
      setStatus(subscribeStatus, "Дозвіл на показ сповіщень не надано.", "error");
      return;
    }

    await navigator.serviceWorker.register("/sw.js");
    const registration = await navigator.serviceWorker.ready;

    const keyResponse = await fetch("/api/vapid-public-key");
    const keyData = await readJson(keyResponse);
    if (!keyResponse.ok || !keyData || typeof keyData.publicKey !== "string") {
      throw new Error("Не вдалося отримати публічний VAPID-ключ.");
    }

    const applicationServerKey = urlBase64ToUint8Array(keyData.publicKey);
    let subscription = await registration.pushManager.getSubscription();

    if (subscription && subscription.options && subscription.options.applicationServerKey) {
      const existingKey = new Uint8Array(subscription.options.applicationServerKey);
      if (!sameBytes(existingKey, applicationServerKey)) {
        await subscription.unsubscribe();
        subscription = null;
      }
    }

    if (!subscription) {
      subscription = await registration.pushManager.subscribe({
        userVisibleOnly: true,
        applicationServerKey
      });
    }

    const subscriptionJson = subscription.toJSON();
    if (!subscriptionJson || !subscriptionJson.keys || !subscriptionJson.keys.p256dh || !subscriptionJson.keys.auth) {
      throw new Error("Браузер не повернув ключі підписки.");
    }

    const response = await fetch("/api/push/subscribe", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        userId: currentUser.id,
        endpoint: subscription.endpoint,
        p256dh: subscriptionJson.keys.p256dh,
        auth: subscriptionJson.keys.auth
      })
    });
    const data = await readJson(response);

    if (!response.ok) {
      setStatus(subscribeStatus, getErrorMessage(data, "Не вдалося зберегти підписку."), "error");
      return;
    }

    setStatus(subscribeStatus, "Підписку активовано. Тепер можна надсилати сповіщення.", "success");
  } catch (error) {
    const message = error instanceof Error ? error.message : "Не вдалося підписатися на сповіщення.";
    setStatus(subscribeStatus, message, "error");
  } finally {
    subscribing = false;
    updateUserUi();
  }
});

async function sendNotification(toCurrentUser) {
  if (sending) {
    return;
  }

  if (toCurrentUser && !currentUser) {
    setStatus(sendStatus, "Спочатку зареєструйтеся.", "error");
    return;
  }

  const title = titleInput.value.trim();
  const body = bodyInput.value.trim();
  const url = urlInput.value.trim();

  if (!title || !body) {
    setStatus(sendStatus, "Заповніть заголовок і текст сповіщення.", "error");
    return;
  }

  sending = true;
  sendUserButton.disabled = true;
  sendAllButton.disabled = true;

  try {
    const endpoint = toCurrentUser ? `/api/push/send/${currentUser.id}` : "/api/push/broadcast";
    const response = await fetch(endpoint, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ title, body, url })
    });
    const data = await readJson(response);

    if (!response.ok) {
      setStatus(sendStatus, getErrorMessage(data, "Не вдалося надіслати сповіщення."), "error");
      return;
    }

    let message = data.message || "Готово.";
    if (data.removed > 0) {
      message += ` Видалено недійсних підписок: ${data.removed}.`;
    }
    if (data.failed > 0) {
      message += ` Помилок відправки: ${data.failed}.`;
    }

    const hasErrors = data.failed > 0 || (data.total > 0 && data.sent === 0 && data.removed === 0);
    setStatus(sendStatus, message, hasErrors ? "error" : "success");
  } catch {
    setStatus(sendStatus, "Помилка мережі. Перевірте, чи запущений сервер.", "error");
  } finally {
    sending = false;
    sendAllButton.disabled = false;
    updateUserUi();
  }
}

sendUserButton.addEventListener("click", () => sendNotification(true));
sendAllButton.addEventListener("click", () => sendNotification(false));

loadSavedUser();
updateUserUi();
