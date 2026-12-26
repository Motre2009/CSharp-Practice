using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PushNotifications.Data;
using WebPush;
using PushSubscriptionModel = PushNotifications.Models.PushSubscription;

namespace PushNotifications.Services;

public record PushSendResult(int Total, int Sent, int Removed, int Failed);

public sealed class PushNotificationService : IDisposable
{
    private readonly AppDbContext _db;
    private readonly ILogger<PushNotificationService> _logger;
    private readonly VapidDetails _vapidDetails;
    private readonly WebPushClient _webPushClient = new();

    public PushNotificationService(AppDbContext db, IConfiguration configuration, ILogger<PushNotificationService> logger)
    {
        _db = db;
        _logger = logger;

        var subject = configuration["Vapid:Subject"]
            ?? throw new InvalidOperationException("Vapid:Subject is not configured.");
        var publicKey = configuration["Vapid:PublicKey"]
            ?? throw new InvalidOperationException("Vapid:PublicKey is not configured.");
        var privateKey = configuration["Vapid:PrivateKey"]
            ?? throw new InvalidOperationException("Vapid:PrivateKey is not configured.");

        _vapidDetails = new VapidDetails(subject, publicKey, privateKey);
    }

    public async Task<PushSendResult> SendToUserAsync(int userId, string title, string body, string? url, CancellationToken cancellationToken)
    {
        var subscriptions = await _db.PushSubscriptions
            .Where(subscription => subscription.UserId == userId)
            .ToListAsync(cancellationToken);

        _logger.LogInformation("Sending push notification to user {UserId}: {SubscriptionCount} subscription(s)", userId, subscriptions.Count);

        return await SendToSubscriptionsAsync(subscriptions, BuildPayload(title, body, url), cancellationToken);
    }

    public async Task<PushSendResult> BroadcastAsync(string title, string body, string? url, CancellationToken cancellationToken)
    {
        var subscriptions = await _db.PushSubscriptions.ToListAsync(cancellationToken);

        _logger.LogInformation("Sending broadcast push notification: {SubscriptionCount} subscription(s)", subscriptions.Count);

        return await SendToSubscriptionsAsync(subscriptions, BuildPayload(title, body, url), cancellationToken);
    }

    private async Task<PushSendResult> SendToSubscriptionsAsync(
        List<PushSubscriptionModel> subscriptions,
        string payload,
        CancellationToken cancellationToken)
    {
        var sent = 0;
        var failed = 0;
        var invalidSubscriptions = new List<PushSubscriptionModel>();

        foreach (var subscription in subscriptions)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var pushSubscription = new WebPush.PushSubscription(subscription.Endpoint, subscription.P256dh, subscription.Auth);
                await _webPushClient.SendNotificationAsync(pushSubscription, payload, _vapidDetails, cancellationToken);
                sent++;
                _logger.LogInformation(
                    "Push notification sent to subscription {SubscriptionId} of user {UserId}",
                    subscription.Id,
                    subscription.UserId);
            }
            catch (WebPushException exception) when (exception.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Gone)
            {
                invalidSubscriptions.Add(subscription);
                _logger.LogWarning(
                    "Push subscription {SubscriptionId} of user {UserId} is no longer valid: {StatusCode}. It will be removed.",
                    subscription.Id,
                    subscription.UserId,
                    (int)exception.StatusCode);
            }
            catch (WebPushException exception)
            {
                failed++;
                _logger.LogWarning(
                    "Push service rejected notification for subscription {SubscriptionId} of user {UserId}: {StatusCode} {Message}",
                    subscription.Id,
                    subscription.UserId,
                    (int)exception.StatusCode,
                    exception.Message);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                failed++;
                _logger.LogError(
                    exception,
                    "Unexpected error while sending push notification to subscription {SubscriptionId} of user {UserId}",
                    subscription.Id,
                    subscription.UserId);
            }
        }

        var removed = 0;
        if (invalidSubscriptions.Count > 0)
        {
            _db.PushSubscriptions.RemoveRange(invalidSubscriptions);
            await _db.SaveChangesAsync(cancellationToken);
            removed = invalidSubscriptions.Count;
            _logger.LogInformation("Removed {RemovedCount} invalid push subscription(s)", removed);
        }

        return new PushSendResult(subscriptions.Count, sent, removed, failed);
    }

    private static string BuildPayload(string title, string body, string? url)
    {
        return JsonSerializer.Serialize(new
        {
            title = title.Trim(),
            body = body.Trim(),
            url = string.IsNullOrWhiteSpace(url) ? "/" : url.Trim()
        });
    }

    public void Dispose()
    {
        _webPushClient.Dispose();
    }
}
