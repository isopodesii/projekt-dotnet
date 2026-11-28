using Domain;

namespace Application;

public class EmailNotificationStrategy : INotificationSender {
    public NotificationChannel Channel => NotificationChannel.Email;

    public Task SendAsync(Notification notification, Recipient recipient, CancellationToken cancellationToken = default) {
        if (!recipient.CanReceive(NotificationChannel.Email) || string.IsNullOrWhiteSpace(notification.Subject)) {
            notification.MarkAsFailed();
            return Task.CompletedTask;
        }
        
        // Tutaj będzie podpięta realna wysyłka
        Console.WriteLine($"[EMAIL] To: {recipient.Email} | Topic: {notification.Subject} | Body: {notification.Body}");
        notification.MarkAsSent();
        
        return Task.CompletedTask;
    }
}