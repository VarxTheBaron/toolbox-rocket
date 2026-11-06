namespace LegacyPaymentGateway;

public class RefundService(IPaymentGateway paymentGateway)
{
    public async Task<RefundResult> RefundAsync(string transactionId, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive.", nameof(amount));

        PaymentGatewayRefundResult result = await paymentGateway.RefundAsync(transactionId, amount);

        if (result.Success)
            return RefundResult.Ok();

        string message = result.Error switch
        {
            PaymentGatewayRefundError.RefundLargerThanTransaction => "Beloppet är större än köpet.",
            PaymentGatewayRefundError.TransactionNotFound => "Köpet hittades inte.",
            _ => "Återbetalningen kunde inte genomföras."
        };

        return RefundResult.Fail(message);
    }
}
