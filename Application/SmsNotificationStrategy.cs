using Domain;

namespace Application;

public class SmsNotificationStrategy : INotificationSender {
    public NotificationChannel Channel => NotificationChannel.Sms;

    public Task SendAsync(Notification notification, Recipient recipient, CancellationToken cancellationToken = default) {
        if (!recipient.CanReceive(NotificationChannel.Sms)) {
            notification.MarkAsFailed();
            return Task.CompletedTask; 
        }
        
        // Tutaj będzie podpięta realna wysyłka
        Console.WriteLine($"[SMS] To: {recipient.PhoneNumber} | Body: {notification.Body}");
        notification.MarkAsSent();

        return Task.CompletedTask;
    }

}