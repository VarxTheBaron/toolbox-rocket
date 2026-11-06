using LegacyPay.Sdk;

namespace LegacyPaymentGateway;

public class LegacyPayAdapter(LegacyPayClient legacyPay) : IPaymentGateway
{
    public Task<PaymentGatewayChargeResult> ChargeAsync(decimal amount, string currency, Card card)
    {
        int amountInOre = (int)Math.Round(amount * 100m);
        string? expiry = $"{card.ExpiryMonth:00}{card.ExpiryYear % 100:00}";
        int code = legacyPay.Charge(card.Number, expiry, amountInOre, currency, out var reference, out var error);

        if (code == 0)
            return Task.FromResult(PaymentGatewayChargeResult.Ok(reference));

        Console.WriteLine($"LegacyPay error {code}: {error}");

        /* TemporaryError är med här för att kunna styra beteendet för när, hur och hur många
        gånger man gör extra betalningsförsök i service. Det är service som ansvarar för återförsök. */
        PaymentGatewayChargeError errorType = code switch
        {
            14 => PaymentGatewayChargeError.CardFormat,
            51 => PaymentGatewayChargeError.NotSufficientFunds,
            54 => PaymentGatewayChargeError.CardExpired,
            96 => PaymentGatewayChargeError.TemporaryError,
            _ => PaymentGatewayChargeError.Unknown
        };

        return Task.FromResult(PaymentGatewayChargeResult.Fail(errorType));
    }

    public Task<PaymentGatewayRefundResult> RefundAsync(string transactionId, decimal amount)
    {
        var amountInOre = (int)Math.Round(amount * 100m);
        var code = legacyPay.Refund(transactionId, amountInOre, out var error);

        if (code == 0)
            return Task.FromResult(PaymentGatewayRefundResult.Ok());

        Console.WriteLine($"LegacyPay error {code}: {error}");

        PaymentGatewayRefundError errorType = code switch
        {
            12 => PaymentGatewayRefundError.TransactionNotFound,
            13 => PaymentGatewayRefundError.RefundLargerThanTransaction,
            _ => PaymentGatewayRefundError.Unknown
        };
        return Task.FromResult(PaymentGatewayRefundResult.Fail(errorType));
    }
}