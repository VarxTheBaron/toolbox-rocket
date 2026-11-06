using LegacyPay.Sdk;
using NovaPay;

namespace LegacyPaymentGateway;

public record PaymentServices(CheckoutService Checkout, RefundService Refunds);

/// <summary>
/// The composition root. The tests only use CreatePaymentServices(), so you may change
/// everything about how the services are built.
/// </summary>
public static class Composition
{
    public static PaymentServices CreatePaymentServices()
    {
        // IPaymentGateway paymentGateway = new LegacyPayAdapter(new LegacyPayClient(merchantId: "TOOLBOX-0042"));
        IPaymentGateway paymentGateway = new NovaPayAdapter(new NovaPayApi("apiKey"));
        return new PaymentServices(new CheckoutService(paymentGateway), new RefundService(paymentGateway));
    }
}
