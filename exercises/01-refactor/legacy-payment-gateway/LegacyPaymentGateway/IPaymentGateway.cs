namespace LegacyPaymentGateway;

public interface IPaymentGateway
{
    // Adaptern ska göra ett försök per anrop, anroparen ansvarar för återförsök.
    public Task<PaymentGatewayChargeResult> ChargeAsync(decimal amount, string currency, Card card);
    public Task<PaymentGatewayRefundResult> RefundAsync(string transactionId, decimal amount);
}