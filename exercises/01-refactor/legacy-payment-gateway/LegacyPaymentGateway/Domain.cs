namespace LegacyPaymentGateway;

/// <summary>Card details as our own app models them.</summary>
public record Card(string Number, int ExpiryMonth, int ExpiryYear);

public record CheckoutResult(bool Success, string? TransactionId, string? ErrorMessage)
{
    public static CheckoutResult Ok(string transactionId) => new(true, transactionId, null);
    public static CheckoutResult Fail(string message) => new(false, null, message);
}

public record RefundResult(bool Success, string? ErrorMessage)
{
    public static RefundResult Ok() => new(true, null);
    public static RefundResult Fail(string message) => new(false, message);
}

public record PaymentGatewayChargeResult(bool Success, string? TransactionId, PaymentGatewayChargeError? Error)
{
    public static PaymentGatewayChargeResult Ok(string transactionId) => new(true, transactionId, null);
    public static PaymentGatewayChargeResult Fail(PaymentGatewayChargeError error) => new(false, null, error);
}

public record PaymentGatewayRefundResult(bool Success, PaymentGatewayRefundError? Error)
{
    public static PaymentGatewayRefundResult Ok() => new(true, null);
    public static PaymentGatewayRefundResult Fail(PaymentGatewayRefundError error) => new(false, error);
}

public enum PaymentGatewayChargeError
{
    CardFormat,
    CardExpired,
    NotSufficientFunds,
    TemporaryError,
    Unknown
}

public enum PaymentGatewayRefundError
{
    RefundLargerThanTransaction,
    TransactionNotFound,
    Unknown,
}