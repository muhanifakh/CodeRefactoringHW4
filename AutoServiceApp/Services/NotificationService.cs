using AutoServiceApp.Models;

namespace AutoServiceApp.Services;

public class NotificationService
{
    public SmsNotifier SmsNotifier { get; } = new();
    public EmailSender EmailSender { get; } = new();
    public List<string> Notifications { get; } = new();

    public void NotifyAboutStatus(RepairOrder order, string type)
    {
        var phone = order.Customer?.Phone ?? "";
        var email = order.Customer?.Email ?? "";
        var text = $"Order {order.OrderNumber}: new status {order.Status}";

        if (type == "sms")
            SmsNotifier.Send(phone, "Order status", text);
        else if (type == "email")
            EmailSender.Send(email, "Order status", text);
        else
        {
            SmsNotifier.Send(phone, "Order status", text);
            EmailSender.Send(email, "Order status", text);
        }
        Notifications.Add($"{DateTime.Now:g}: {type} {text}");
    }
}