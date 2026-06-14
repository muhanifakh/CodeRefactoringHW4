namespace AutoServiceApp.Services;

public class SmsNotifier : INotificationChannel
{
    public List<string> SentMessages { get; } = new();

    public void Send(string recipient, string subject, string message)
    {
        SentMessages.Add($"SMS {DateTime.Now:g} -> {recipient}: {message}");
    }
}