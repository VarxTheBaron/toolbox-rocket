namespace OrderNotifications;

// OrderService works. But it knows about EVERYONE who cares about a new order.
// Product wants a Slack message too, and next month a "review request" email
// two days later... Each new wish means editing this class again.
public class OrderService(
    Inventory inventory)
{
    private readonly List<Order> _orders = [];

    public IReadOnlyList<Order> Orders => _orders;

    public event Action<Order>? OrderPlaced;

    public void PlaceOrder(Order order)
    {
        if (order.Lines.Count == 0)
            throw new ArgumentException("An order must have at least one line.", nameof(order));

        // Reserve stock. Throws InsufficientStockException if anything is missing.
        inventory.ReserveAll(order.Lines);

        _orders.Add(order);

        OrderPlaced?.Invoke(order);
    }
}
