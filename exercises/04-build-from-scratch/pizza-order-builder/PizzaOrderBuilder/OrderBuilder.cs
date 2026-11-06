namespace PizzaOrderBuilder;

/// <summary>
/// 🛠️ YOUR JOB: build an Order step by step.
///
/// Rules (see the README for details):
///  - At least one pizza.                           -> Build throws InvalidOperationException
///  - Quantity must be at least 1.                  -> AddPizza throws ArgumentOutOfRangeException
///  - Exactly one of DeliverTo / PickUp must be chosen. The last call wins.
///    Neither chosen                                -> Build throws InvalidOperationException
///  - Empty delivery address                        -> DeliverTo throws ArgumentException
///  - Delivery costs PriceList.DeliveryFee, unless the pizzas cost at least
///    PriceList.FreeDeliveryFrom. Pick-up is always free.
///  - At(time) is optional. Without it, RequestedTime is null ("as soon as possible").
/// </summary>
public class OrderBuilder()
{
    private List<OrderLine> _lines = [];
    private string? _address;
    private DeliveryMethod _deliveryMethod = DeliveryMethod.NotChosen;
    private DateTimeOffset? _at;


    /// <summary>Add a pizza built inline: .AddPizza(p => p.WithSize(PizzaSize.Large).AddTopping("Skinka"))</summary>
    public OrderBuilder AddPizza(Func<PizzaBuilder, PizzaBuilder> configure, int quantity = 1)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 1);

        Pizza pizza = configure(new PizzaBuilder()).Build();

        return AddPizza(pizza, quantity);
    }

    /// <summary>Add a pizza that was built elsewhere.</summary>
    public OrderBuilder AddPizza(Pizza pizza, int quantity = 1)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 1);

        _lines.Add(new(pizza, quantity));
        return this;
    }

    public OrderBuilder DeliverTo(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Address may not be null, empty or whitespace");

        _address = address;
        _deliveryMethod = DeliveryMethod.Delivery;
        return this;
    }

    public OrderBuilder PickUp()
    {
        _address = null;
        _deliveryMethod = DeliveryMethod.PickUp;
        return this;
    }

    public OrderBuilder At(DateTimeOffset requestedTime)
    {
        _at = requestedTime;
        return this;
    }

    public Order Build()
    {
        if (_lines.Count == 0) throw new InvalidOperationException("Orders may not be empty");

        string? deliveryAddress = _deliveryMethod switch
        {
            DeliveryMethod.NotChosen => throw new InvalidOperationException("Delivery method is required."),
            DeliveryMethod.Delivery => _address,
            DeliveryMethod.PickUp => null,
            _ => throw new InvalidOperationException("Delivery method is required.")
        };

        decimal deliveryFee = _deliveryMethod == DeliveryMethod.PickUp ? 0m : PriceList.DeliveryFee;
        if (_lines.Sum(line => line.LineTotal) >= PriceList.FreeDeliveryFrom) deliveryFee = 0m;

        Order order = new Order([.. _lines], deliveryAddress, _at, deliveryFee);

        return order;
    }
}

enum DeliveryMethod
{
    NotChosen,
    PickUp,
    Delivery
}