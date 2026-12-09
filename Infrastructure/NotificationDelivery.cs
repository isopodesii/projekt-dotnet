using Domain;

namespace Infrastructure;

public class NotificationDelivery {
    public Guid Id { get; set; }
    public Guid NotificationId { get; set; }
    public Guid RecipientId { get; set; }
    public NotificationChannel Channel { get; set; }
    public NotificationStatus Status { get; set; }
    public string? FailureReason { get; set; }
    public DateTime ProcessedAtUtc { get; set; }

    public Notification Notification { get; set; } = null!;
    public Recipient Recipient { get; set; } = null!;
}