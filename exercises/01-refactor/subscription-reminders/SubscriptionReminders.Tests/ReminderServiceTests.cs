namespace SubscriptionReminders.Tests;

// 👋 This file is yours. Once ReminderService gets its dependencies injected,
// write fast, isolated unit tests here with fake dependencies. See step 5 in the README.
public class ReminderServiceTests
{
    [Fact]
    public void Sends_Reminder_At_Seven_days_And_Not_At_Eight_Days()
    {
        var time = new MockTimeprovider(new DateTimeOffset(2026, 10, 10, 12, 0, 0, TimeSpan.Zero));
        var today = DateOnly.FromDateTime(time.GetUtcNow().DateTime);
        var customers = new List<Customer>
        {
            new Customer("anna@example.com", "Anna", today.AddDays(8), AutoRenew: false),
            new Customer("bo@example.com", "Bo", today.AddDays(7), AutoRenew: false),
        };
        var emailSender = new MockEmailSender();

        var service = new ReminderService(new MockCustomerRepository(customers), emailSender, time);

        service.SendRenewalReminders();

        Assert.Empty(emailSender.EmailsSent.Where(e => e.to == "anna@example.com").ToList());
        Assert.Single(emailSender.EmailsSent.Where(e => e.to == "bo@example.com").ToList());
    }

    [Fact]
    public void Does_Not_Send_Reminder_To_Autorenew_Enabled_Customers()
    {
        var time = new MockTimeprovider(new DateTimeOffset(2026, 10, 10, 12, 0, 0, TimeSpan.Zero));
        var today = DateOnly.FromDateTime(time.GetUtcNow().DateTime);
        var customers = new List<Customer>
        {
            new Customer("anna@example.com", "Anna", today.AddDays(7), AutoRenew: true),
        };
        var emailSender = new MockEmailSender();

        var service = new ReminderService(new MockCustomerRepository(customers), emailSender, time);

        service.SendRenewalReminders();

        Assert.Empty(emailSender.EmailsSent);
    }

    [Fact]
    public void Does_Not_Send_Reminder_If_Expired()
    {
        var time = new MockTimeprovider(new DateTimeOffset(2026, 10, 10, 12, 0, 0, TimeSpan.Zero));
        var today = DateOnly.FromDateTime(time.GetUtcNow().DateTime);
        var customers = new List<Customer>
        {
            new Customer("anna@example.com", "Anna", today.AddDays(-1), AutoRenew: false),
        };
        var emailSender = new MockEmailSender();

        var service = new ReminderService(new MockCustomerRepository(customers), emailSender, time);

        service.SendRenewalReminders();

        Assert.Empty(emailSender.EmailsSent);
    }

    [Fact]
    public void Sends_Out_Correct_Email_If_Expired_Today()
    {
        var time = new MockTimeprovider(new DateTimeOffset(2026, 10, 10, 12, 0, 0, TimeSpan.Zero));
        var today = DateOnly.FromDateTime(time.GetUtcNow().DateTime);
        var customers = new List<Customer>
        {
            new Customer("anna@example.com", "Anna", today, AutoRenew: false),
        };
        var emailSender = new MockEmailSender();

        var service = new ReminderService(new MockCustomerRepository(customers), emailSender, time);

        service.SendRenewalReminders();

        Assert.Single(emailSender.EmailsSent);
        Assert.Equal(new("anna@example.com", "Dags att förnya!", $"Hej {customers[0].Name}! Din prenumeration går ut idag."), emailSender.EmailsSent[0]);
    }

    [Fact]
    public void Sends_Out_During_Leap_Year()
    {
        var time = new MockTimeprovider(new DateTimeOffset(2028, 2, 25, 12, 0, 0, TimeSpan.Zero));
        var subExpiryDate = new DateOnly(2028, 3, 3);
        var customers = new List<Customer>
        {
            new Customer("anna@example.com", "Anna", subExpiryDate, AutoRenew: false),
        };
        var emailSender = new MockEmailSender();

        var service = new ReminderService(new MockCustomerRepository(customers), emailSender, time);

        service.SendRenewalReminders();

        Assert.Single(emailSender.EmailsSent);
    }
}

public class MockCustomerRepository(IReadOnlyList<Customer> customers) : ICustomerRepository
{

    public IReadOnlyList<Customer> GetAllCustomers()
    {
        return customers;
    }
}

public class MockEmailSender : IEmailSender
{
    public List<SentEmail> EmailsSent { get; set; } = [];
    public void Send(string to, string subject, string body)
    {
        EmailsSent.Add(new(to, subject, body));
    }
    public record SentEmail(string to, string subject, string body);
}

public class MockTimeprovider(DateTimeOffset offset) : TimeProvider
{
    public override DateTimeOffset GetUtcNow()
    {
        return offset;
    }

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}