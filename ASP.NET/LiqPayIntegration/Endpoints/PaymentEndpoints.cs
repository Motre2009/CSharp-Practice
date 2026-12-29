using LiqPayIntegration.Abstractions;
using LiqPayIntegration.Providers.LiqPay;
using LiqPayIntegration.Services;
using Microsoft.AspNetCore.Mvc;

namespace LiqPayIntegration.Endpoints;

public static class PaymentEndpoints
{
    public static IEndpointRouteBuilder MapPaymentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/payments");

        group.MapPost("", CreatePayment)
            .WithName("CreatePayment");

        group.MapGet("/{id:guid}/status", GetPaymentStatus)
            .WithName("GetPaymentStatus");

        group.MapGet("/test-form", GetTestForm)
            .WithName("TestPaymentForm");

        app.MapMethods("/payment/result", ["GET", "POST"], GetResultPage)
            .WithName("PaymentResult");

        return app;
    }

    private static async Task<IResult> CreatePayment(
        [FromBody] CreatePaymentRequest request,
        PaymentService paymentService,
        CancellationToken ct)
    {
        try
        {
            var payment = await paymentService.CreatePaymentAsync(request, ct);
            var checkoutUrl = await paymentService.InitiatePaymentAsync(
                payment.Id, LiqPayPaymentProvider.Name, ct);

            return Results.Ok(new
            {
                paymentId = payment.Id,
                checkoutUrl
            });
        }
        catch (ArgumentException exception)
        {
            return Results.BadRequest(new { error = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return Results.Conflict(new { error = exception.Message });
        }
        catch (NotSupportedException exception)
        {
            return Results.BadRequest(new { error = exception.Message });
        }
        catch (KeyNotFoundException exception)
        {
            return Results.NotFound(new { error = exception.Message });
        }
    }

    private static async Task<IResult> GetPaymentStatus(
        Guid id,
        PaymentService paymentService,
        CancellationToken ct)
    {
        var payment = await paymentService.GetPaymentAsync(id, ct);
        if (payment is null)
        {
            return Results.NotFound();
        }

        return Results.Ok(new
        {
            payment.Id,
            payment.OrderId,
            payment.Status,
            payment.Provider,
            payment.ProviderTransactionId,
            payment.Amount,
            payment.Currency
        });
    }

    private static IResult GetTestForm()
    {
        return Results.Content("""
            <!DOCTYPE html>
            <html lang="uk">
            <head>
                <meta charset="utf-8">
                <title>LiqPay Test</title>
                <style>
                    body { font-family: sans-serif; max-width: 640px; margin: 40px auto; padding: 0 16px; }
                    button { padding: 10px 16px; cursor: pointer; }
                    button:disabled { cursor: wait; }
                    #result { margin-top: 20px; }
                </style>
            </head>
            <body>
                <h1>Тестова оплата LiqPay</h1>
                <p>Сума: 100 грн</p>
                <button id="payButton" type="button">Оплатити 100 грн</button>
                <div id="result"></div>
                <script>
                    const button = document.getElementById('payButton');
                    const result = document.getElementById('result');

                    function newIdempotencyKey() {
                        if (crypto.randomUUID) {
                            return crypto.randomUUID();
                        }
                        return 'test-' + Date.now() + '-' + Math.random().toString(16).slice(2);
                    }

                    function showMessage(text) {
                        result.replaceChildren();
                        const message = document.createElement('p');
                        message.textContent = text;
                        result.appendChild(message);
                    }

                    button.addEventListener('click', async () => {
                        button.disabled = true;
                        showMessage('Створюємо платіж...');

                        try {
                            const response = await fetch('/api/payments', {
                                method: 'POST',
                                headers: { 'Content-Type': 'application/json' },
                                body: JSON.stringify({
                                    amount: 100,
                                    currency: 'UAH',
                                    description: 'Test payment',
                                    idempotencyKey: newIdempotencyKey()
                                })
                            });

                            const data = await response.json().catch(() => ({}));

                            if (!response.ok) {
                                showMessage(data.error || ('Помилка: ' + response.status));
                                return;
                            }

                            result.replaceChildren();
                            const link = document.createElement('a');
                            link.href = data.checkoutUrl;
                            link.target = '_blank';
                            link.rel = 'noopener noreferrer';
                            link.textContent = 'Перейти до оплати LiqPay';
                            result.appendChild(link);

                            const paymentId = document.createElement('p');
                            paymentId.textContent = 'Payment ID: ' + data.paymentId;
                            result.appendChild(paymentId);
                        } catch (error) {
                            showMessage('Помилка мережі');
                        } finally {
                            button.disabled = false;
                        }
                    });
                </script>
            </body>
            </html>
            """, "text/html; charset=utf-8");
    }

    private static IResult GetResultPage()
    {
        return Results.Content("""
            <!DOCTYPE html>
            <html lang="uk">
            <head>
                <meta charset="utf-8">
                <title>Результат оплати</title>
            </head>
            <body>
                <h1>Повернення з LiqPay</h1>
                <p>Платіж прийнято в обробку. Статус оновиться після отримання повідомлення від LiqPay.</p>
                <p><a href="/api/payments/test-form">Створити ще один тестовий платіж</a></p>
            </body>
            </html>
            """, "text/html; charset=utf-8");
    }
}
