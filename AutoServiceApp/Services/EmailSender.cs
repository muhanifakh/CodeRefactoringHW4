namespace AutoServiceApp.Services;

public class EmailSender : INotificationChannel
{
    public List<string> Log { get; } = new();

    public void Send(string recipient, string subject, string message)
    {
        Log.Add($"EMAIL {DateTime.Now:g} -> {recipient}: {subject} {message}");
    }
}