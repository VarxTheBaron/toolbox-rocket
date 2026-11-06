namespace LegacyPaymentGateway;

public class CheckoutService(IPaymentGateway paymentGateway)
{
    public async Task<CheckoutResult> CheckoutAsync(decimal amount, string currency, Card card)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive.", nameof(amount));

        PaymentGatewayChargeResult result = await paymentGateway.ChargeAsync(amount, currency, card);

        if (!result.Success && result.Error == PaymentGatewayChargeError.TemporaryError)
        {
            result = await paymentGateway.ChargeAsync(amount, currency, card);
        }

        if (result.Success)
            return CheckoutResult.Ok(result.TransactionId!);

        string message = result.Error switch
        {
            PaymentGatewayChargeError.CardFormat => "Ogiltigt kortnummer.",
            PaymentGatewayChargeError.NotSufficientFunds => "Kortet saknar täckning.",
            PaymentGatewayChargeError.CardExpired => "Kortet har gått ut.",
            _ => "Betalningen kunde inte genomföras. Försök igen senare."
        };
        return CheckoutResult.Fail(message);
    }
}
