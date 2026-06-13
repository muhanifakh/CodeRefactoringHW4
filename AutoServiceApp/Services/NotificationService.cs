using AutoServiceApp.Models;

namespace AutoServiceApp.Services;

public class NotificationService
{
    public SmsNotifier SmsNotifier { get; set; } = new();
    public EmailSender EmailSender { get; set; } = new();
    public List<string> Notifications { get; set; } = new();

    public void NotifyAboutStatus(RepairOrder order, string type)
    {
        var phone = order.Customer?.Phone ?? "";
        var email = order.Customer?.Email ?? "";
        var text = $"Order {order.OrderNumber}: new status {order.Status}";
        if (type == "sms")
            SmsNotifier.SendSms(phone, text);
        else if (type == "email")
            EmailSender.Send(email, "Order status", text);
        else
        {
            SmsNotifier.SendSms(phone, text);
            EmailSender.Send(email, "Order status", text);
        }
        Notifications.Add($"{DateTime.Now:g}: {type} {text}");
    }
}