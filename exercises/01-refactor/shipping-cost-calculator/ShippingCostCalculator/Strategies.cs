namespace ShippingCostCalculator;

public interface IShippingStrategy
{
    public string DisplayName { get; }
    public decimal CalculateCost(Parcel parcel);
    public int EstimateDeliveryDays(Parcel parcel);
}

public class Pickup : IShippingStrategy
{
    public string DisplayName => "Hämtas i butik";

    public decimal CalculateCost(Parcel parcel) => 0m;

    public int EstimateDeliveryDays(Parcel parcel) => 0;
}

public class Standard : IShippingStrategy
{
    public string DisplayName => "Standardfrakt";

    public decimal CalculateCost(Parcel parcel)
    {
        decimal cost;

        if (parcel.WeightKg <= 1)
            cost = 49m;
        else if (parcel.WeightKg <= 5)
            cost = 79m;
        else
            cost = 79m + (parcel.WeightKg - 5) * 10m;

        return cost;
    }

    public int EstimateDeliveryDays(Parcel parcel) => parcel.WeightKg > 5 ? 4 : 3;
}

public class Express : IShippingStrategy
{
    public string DisplayName => "Expressfrakt";

    public decimal CalculateCost(Parcel parcel)
    {
        decimal cost;

        if (parcel.WeightKg > 20)
            throw new InvalidOperationException("Express only accepts parcels up to 20 kg.");
        cost = 149m + parcel.WeightKg * 15m;

        return cost;
    }

    public int EstimateDeliveryDays(Parcel parcel) => 1;
}

public class International : IShippingStrategy
{
    public string DisplayName => "Internationell frakt";

    public decimal CalculateCost(Parcel parcel)
    {
        decimal cost;
        if (parcel.DestinationCountry == "SE")
            throw new InvalidOperationException("Use a domestic method for Swedish addresses.");
        if (DestinationCountryIsClose(parcel.DestinationCountry))
            cost = 150m + parcel.WeightKg * 20m;
        else
            cost = 250m + parcel.WeightKg * 35m;
        return cost;
    }

    public int EstimateDeliveryDays(Parcel parcel)
    {
        if (DestinationCountryIsClose(parcel.DestinationCountry))
            return 5;
        return 10;
    }

    private bool DestinationCountryIsClose(string destinationCountry) => destinationCountry == "NO" || destinationCountry == "DK" || destinationCountry == "FI";
}

