namespace ShippingCostCalculator;

public class ShippingCalculator
{
    public decimal CalculateCost(Parcel parcel, ShippingMethod method)
    {
        if (parcel.WeightKg <= 0)
            throw new ArgumentException("Weight must be positive.", nameof(parcel));

        decimal cost = GetShippingStrategy(method).CalculateCost(parcel);

        return Math.Round(cost, 2);
    }

    public int EstimateDeliveryDays(Parcel parcel, ShippingMethod method)
    {
        return GetShippingStrategy(method).EstimateDeliveryDays(parcel);
    }

    public string GetDisplayName(ShippingMethod method)
    {
        return GetShippingStrategy(method).DisplayName;
    }

    private IShippingStrategy GetShippingStrategy(ShippingMethod method)
    {

        switch (method)
        {
            case ShippingMethod.Standard:
                return new Standard();
            case ShippingMethod.Express:
                return new Express();
            case ShippingMethod.Pickup:
                return new Pickup();
            case ShippingMethod.International:
                return new International();
            default:
                throw new ArgumentOutOfRangeException(nameof(method), method, "Unknown shipping method.");
        }
    }
}
