namespace OrderNotifications;

/// <summary>Everything the tests need to look at after placing an order.</summary>
public record Shop(
    OrderService Orders,
    EmailOutbox Outbox,
    Inventory Inventory,
    LoyaltyProgram Loyalty,
    SalesStatistics Statistics,
    PickingQueue Picking,
    SlackChannel Slack);

/// <summary>
/// The composition root: the ONE place where objects are created and wired together.
/// You may change this file freely during the refactoring. The tests only use Composition.CreateShop.
/// </summary>
public static class Composition
{
    public static Shop CreateShop(Dictionary<string, int> initialStock)
    {
        var outbox = new EmailOutbox();
        var inventory = new Inventory(initialStock);
        var loyalty = new LoyaltyProgram();
        var statistics = new SalesStatistics();
        var picking = new PickingQueue();
        var slack = new SlackChannel();

        var orders = new OrderService(inventory);

        // Confirmation email to the customer
        orders.OrderPlaced += (Order order) => outbox.Send(
            order.CustomerEmail,
            "Tack för din order!",
            $"Din order {order.Id} på {order.Total:0.00} kr är mottagen.");

        // One loyalty point per full 10 kr
        orders.OrderPlaced += (Order order) =>
        {
            var points = (int)Math.Floor(order.Total / 10m);
            loyalty.AddPoints(order.CustomerId, points);
        };

        // Sales team wants to know about big orders
        orders.OrderPlaced += (Order order) =>
        {
            if (order.Total >= 1000m)
            {
                outbox.Send(
                    "sales@toolbox-shop.se",
                    "Stor order!",
                    $"Kund {order.CustomerId} lade en order på {order.Total:0.00} kr.");
            }
        };

        // Statistics for the dashboard
        orders.OrderPlaced += statistics.Record;

        // Tell the warehouse to start picking
        orders.OrderPlaced += picking.Enqueue;

        return new Shop(orders, outbox, inventory, loyalty, statistics, picking, slack);
    }
}
