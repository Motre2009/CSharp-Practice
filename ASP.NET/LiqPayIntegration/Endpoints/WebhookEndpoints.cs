using LiqPayIntegration.Options;
using LiqPayIntegration.Providers.LiqPay;
using LiqPayIntegration.Services;
using Microsoft.Extensions.Options;

namespace LiqPayIntegration.Endpoints;

public static class WebhookEndpoints
{
    public static IEndpointRouteBuilder MapWebhookEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/webhooks/liqpay", HandleLiqPayWebhook)
            .WithName("LiqPayWebhook");

        return app;
    }

    private static async Task<IResult> HandleLiqPayWebhook(
        HttpRequest request,
        IOptions<LiqPayOptions> options,
        PaymentService paymentService,
        ILogger<Program> logger,
        CancellationToken ct)
    {
        if (!request.HasFormContentType)
        {
            logger.LogWarning("LiqPay webhook ignored: request is not form data");
            return Results.Ok();
        }

        IFormCollection form;
        try
        {
            form = await request.ReadFormAsync(ct);
        }
        catch (InvalidDataException exception)
        {
            logger.LogWarning(exception, "LiqPay webhook ignored: failed to read form data");
            return Results.Ok();
        }

        var data = form["data"].ToString();
        var signature = form["signature"].ToString();

        if (string.IsNullOrWhiteSpace(data) || string.IsNullOrWhiteSpace(signature))
        {
            logger.LogWarning("LiqPay webhook ignored: missing data or signature");
            return Results.Ok();
        }

        var isValid = LiqPaySignatureHelper.VerifySignature(
            data,
            signature,
            options.Value.PrivateKey,
            options.Value.SignatureAlgorithm);

        if (!isValid)
        {
            logger.LogWarning("LiqPay webhook ignored: invalid signature");
            return Results.Ok();
        }

        var payload = LiqPaySignatureHelper.DecodeWebhookData(data);
        if (payload is null)
        {
            logger.LogWarning("LiqPay webhook ignored: failed to decode payload");
            return Results.Ok();
        }

        var orderId = LiqPayJsonHelper.GetString(payload.Value, "order_id");
        var status = LiqPayJsonHelper.GetString(payload.Value, "status");
        var transactionId = LiqPayJsonHelper.GetString(payload.Value, "transaction_id");
        var amount = LiqPayJsonHelper.GetDecimal(payload.Value, "amount");
        var currency = LiqPayJsonHelper.GetString(payload.Value, "currency");

        logger.LogInformation(
            "LiqPay webhook received: order={OrderId}, status={Status}, txId={TxId}, amount={Amount}, currency={Currency}",
            orderId,
            status,
            transactionId,
            amount,
            currency);

        if (!Guid.TryParse(orderId, out var paymentId))
        {
            logger.LogWarning("LiqPay webhook ignored: invalid order_id {OrderId}", orderId);
            return Results.Ok();
        }

        await paymentService.UpdatePaymentFromWebhookAsync(
            paymentId,
            transactionId,
            amount,
            currency,
            LiqPayStatusMapper.Map(status),
            payload.Value.GetRawText(),
            ct);

        return Results.Ok();
    }
}
