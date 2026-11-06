namespace SubscriptionReminders;

public class ReminderService(ICustomerRepository repository, IEmailSender emailSender, TimeProvider time)
{
    public ReminderResult SendRenewalReminders()
    {
        var today = DateOnly.FromDateTime(time.GetLocalNow().DateTime);

        var customersToRemind = repository.GetAllCustomers()
            .Where(c => !c.AutoRenew)
            .Where(c => c.SubscriptionEndsOn >= today && c.SubscriptionEndsOn <= today.AddDays(7))
            .OrderBy(c => c.SubscriptionEndsOn)
            .ThenBy(c => c.Email)
            .ToList();

        foreach (var customer in customersToRemind)
        {
            var daysLeft = customer.SubscriptionEndsOn.DayNumber - today.DayNumber;
            var body = daysLeft == 0
                ? $"Hej {customer.Name}! Din prenumeration går ut idag."
                : $"Hej {customer.Name}! Din prenumeration går ut om {daysLeft} dagar, den {customer.SubscriptionEndsOn:yyyy-MM-dd}.";

            emailSender.Send(customer.Email, "Dags att förnya!", body);
        }

        return new ReminderResult(customersToRemind.Select(c => c.Email).ToList());
    }
}

public interface ICustomerRepository
{
    public IReadOnlyList<Customer> GetAllCustomers();
}

public interface IEmailSender
{
    public void Send(string to, string subject, string body);
}
