namespace Domain;

// Wysyłka pojedynczego powiadomienia danym kanałem
public interface INotificationSender {
    NotificationChannel Channel { get; }
    
    // Asynchroniczne wysłanie pojedynczego powiadomienia
    Task SendAsync(Notification notification, Recipient recipient, CancellationToken cancellationToken= default);
}