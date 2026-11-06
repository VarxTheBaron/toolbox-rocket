namespace SubscriptionReminders;

public static class Composition
{
    public static ReminderService CreateReminderService()
    {

        var repository = new SqlCustomerRepository("Server=prod-db;Database=Shop;Trusted_Connection=True");
        var emailSender = new SmtpEmailSender("smtp.toolbox-shop.se", 587);
        var time = TimeProvider.System;

        return new ReminderService(repository, emailSender, time);
    }
}
