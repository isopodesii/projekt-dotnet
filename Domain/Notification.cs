namespace Domain;

public class Notification {
    public Guid Id { get; private  set; }
    public NotificationChannel Channel { get; private  set; }
    public NotificationStatus Status { get; private  set; }
    public DateTime CreatedAt { get; private  set; }
    public string? Subject { get; private  set; }
    public string Body { get; private  set; } = string.Empty;
    
    private Notification() {}

    public Notification(NotificationChannel channel, string body, string? subject = null) {
        
        // Walidacja poprawności formy powiadomienia/wiadomości
        if(string.IsNullOrWhiteSpace(body))
            throw new ArgumentException("Message cannot be empty.", nameof(body));
        
        if(channel == NotificationChannel.Email && string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("Subject cannot be empty.", nameof(subject));
        
        Id = Guid.NewGuid();
        Channel = channel;
        Status = NotificationStatus.Pending;
        CreatedAt = DateTime.UtcNow;
        Subject = channel == NotificationChannel.Email ? subject?.Trim() : null;
        Body = body.Trim();
    }
    
    public void MarkAsSent() {
        Status = NotificationStatus.Sent;
    }
    
    public void MarkAsFailed() {
        Status = NotificationStatus.Failed;
    }
}