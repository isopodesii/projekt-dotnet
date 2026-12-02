using Domain;

namespace Application;

public class SmsNotificationStrategy : INotificationSender {
    public NotificationChannel Channel => NotificationChannel.Sms;

    public Task SendAsync(Notification notification, Recipient recipient,
        CancellationToken cancellationToken = default) {

        SendForRecipient(notification, recipient);
        return Task.CompletedTask;
    }
    

    public SendResult SendForRecipient(Notification notification, Recipient recipient) {

        if (!recipient.CanReceive(NotificationChannel.Sms)) {
            return new SendResult(false, "No phone number.");
        }
        // Tutaj będzie podpięta realna wysyłka
        Console.WriteLine($"[SMS] To: {recipient.PhoneNumber} | Body: {notification.Body}");
        return new SendResult(true, null);

    }    

}