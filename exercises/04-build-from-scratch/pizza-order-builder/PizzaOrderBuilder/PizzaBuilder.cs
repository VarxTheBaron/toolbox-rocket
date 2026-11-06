namespace PizzaOrderBuilder;

/// <summary>
/// 🛠️ YOUR JOB: build a Pizza step by step. Every With/Add method returns the builder,
/// so calls can be chained. Build() validates and returns an immutable Pizza.
///
/// Rules (see the README for details):
///  - A size is required.                        -> Build throws InvalidOperationException
///  - Crust defaults to Classic.
///  - At most 6 toppings.                         -> Build throws InvalidOperationException
///  - GlutenFree crust is not available in Small. -> Build throws InvalidOperationException
///  - Empty or whitespace toppings are rejected.  -> AddTopping throws ArgumentException
///  - Toppings are trimmed. The same topping may be added twice (double cheese!).
///  - Build can be called many times. Changing the builder afterwards must not
///    change pizzas that were already built.
/// </summary>
public class PizzaBuilder
{
    private Crust _crust;
    private PizzaSize? _pizzaSize;
    private List<string> _toppings;
    private bool _extraCheese;

    public PizzaBuilder()
    {
        _crust = Crust.Classic;
        _pizzaSize = null;
        _toppings = new List<string>();
        _extraCheese = false;
    }

    public PizzaBuilder WithSize(PizzaSize size)
    {
        _pizzaSize = size;
        return this;
    }

    public PizzaBuilder WithCrust(Crust crust)
    {
        _crust = crust;
        return this;
    }

    public PizzaBuilder AddTopping(string topping)
    {
        if (string.IsNullOrWhiteSpace(topping))
            throw new ArgumentException("Topping may not be whitespace, empty or null.");

        _toppings.Add(topping.Trim());
        return this;
    }


    public PizzaBuilder WithExtraCheese()
    {
        _extraCheese = true;
        return this;
    }

    public Pizza Build()
    {
        if (_pizzaSize == null)
            throw new InvalidOperationException("Missing pizza size.");

        if (_toppings.Count > 6)
            throw new InvalidOperationException("Max topping count is 6.");

        if (_crust == Crust.GlutenFree && _pizzaSize == PizzaSize.Small)
            throw new InvalidOperationException("Gluten-free crust is not available in Small.");

        return new Pizza(_pizzaSize.Value, _crust, [.. _toppings], _extraCheese);
    }
}

/// <summary>
/// 🛠️ YOUR JOB: ready-made starting points ("director" style). Each method returns
/// a PizzaBuilder with the toppings already added. The customer still picks the size.
///   Margherita:  Mozzarella, Basilika
///   Vesuvio:     Mozzarella, Skinka
///   Capricciosa: Mozzarella, Skinka, Champinjoner
/// </summary>
public static class PizzaMenu
{
    public static PizzaBuilder Margherita() => new PizzaBuilder().AddTopping("Mozzarella").AddTopping("Basilika");
    public static PizzaBuilder Vesuvio() => new PizzaBuilder().AddTopping("Mozzarella").AddTopping("Skinka");
    public static PizzaBuilder Capricciosa() => new PizzaBuilder().AddTopping("Mozzarella").AddTopping("Skinka").AddTopping("Champinjoner");
}
