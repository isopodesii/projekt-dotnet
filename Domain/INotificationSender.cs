namespace Domain;


public interface INotificationSender {
    NotificationChannel Channel { get; }
    Task<SendResult> SendAsync(Notification notification, Recipient recipient, CancellationToken cancellationToken = default);
}