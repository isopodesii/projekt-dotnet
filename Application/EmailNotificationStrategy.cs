using Domain;

namespace Application;

public class EmailNotificationStrategy : INotificationSender {
    public NotificationChannel Channel => NotificationChannel.Email;

    public Task<SendResult> SendAsync(Notification notification, Recipient recipient,
        CancellationToken cancellationToken = default) {
        var result = SendForRecipient(notification, recipient);
        return Task.FromResult(result);
    }

    public SendResult SendForRecipient(Notification notification, Recipient recipient) {

        if (!recipient.CanReceive(NotificationChannel.Email)) {
            return new SendResult(false, "No e-mail address.");
        }

        if (string.IsNullOrWhiteSpace(notification.Subject)) {
            return new SendResult(false, "No subject.");
        }

    // Tutaj będzie podpięta realna wysyłka
        Console.WriteLine($"[EMAIL] To: {recipient.Email} | Topic: {notification.Subject} | Body: {notification.Body}");
        return new SendResult(true, null);
    }
}