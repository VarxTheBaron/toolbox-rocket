using NovaPay;

namespace LegacyPaymentGateway;

public class NovaPayAdapter(NovaPayApi novaPay) : IPaymentGateway
{
    public async Task<PaymentGatewayChargeResult> ChargeAsync(decimal amount, string currency, Card card)
    {
        NovaChargeRequest request = new(card.Number, card.ExpiryMonth, card.ExpiryYear, amount, currency);

        try
        {
            NovaCharge charge = await novaPay.CreateChargeAsync(request);
            return PaymentGatewayChargeResult.Ok(charge.Id);
        }
        catch (NovaPayException e)
        {
            PaymentGatewayChargeError errorType = e.Code switch
            {
                "invalid_card" => PaymentGatewayChargeError.CardFormat,
                "card_declined" => PaymentGatewayChargeError.NotSufficientFunds,
                "expired_card" => PaymentGatewayChargeError.CardExpired,
                "rate_limited" => PaymentGatewayChargeError.TemporaryError,
                _ => PaymentGatewayChargeError.Unknown
            };

            Console.WriteLine($"NovaPay error {e.Code}: {e.Message}");

            return PaymentGatewayChargeResult.Fail(errorType);
        }
    }

    public async Task<PaymentGatewayRefundResult> RefundAsync(string transactionId, decimal amount)
    {
        try
        {
            await novaPay.RefundAsync(transactionId, amount);
            return PaymentGatewayRefundResult.Ok();
        }
        catch (NovaPayException e)
        {
            PaymentGatewayRefundError errorType = e.Code switch
            {
                "charge_not_found" => PaymentGatewayRefundError.TransactionNotFound,
                "amount_too_large" => PaymentGatewayRefundError.RefundLargerThanTransaction,
                _ => PaymentGatewayRefundError.Unknown
            };

            Console.WriteLine($"NovaPay error {e.Code}: {e.Message}");
            return PaymentGatewayRefundResult.Fail(errorType);
        }
    }
}