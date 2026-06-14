namespace AutoServiceApp.Services;

public interface INotificationChannel
{
    void Send(string recipient, string subject, string message);
}