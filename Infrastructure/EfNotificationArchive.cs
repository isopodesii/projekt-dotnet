using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class EfNotificationArchive : INotificationArchive {
    private readonly AppDbContext _dbContext;

    public EfNotificationArchive(AppDbContext dbContext) {
        _dbContext = dbContext;
    }

    public async Task ArchiveAsync(
        Notification notification,
        Recipient recipient,
        NotificationStatus status,
        string? reason = null,
        CancellationToken cancellationToken = default) {

        var notificationExists = await _dbContext.Notifications
            .AnyAsync(n => n.Id == notification.Id, cancellationToken);

        if (!notificationExists) {
            await _dbContext.Notifications.AddAsync(notification, cancellationToken);
        }

        var delivery = new NotificationDelivery {
            Id = Guid.NewGuid(),
            NotificationId = notification.Id,
            RecipientId = recipient.Id,
            Channel = notification.Channel,
            Status = status,
            FailureReason = reason,
            ProcessedAtUtc = DateTime.UtcNow
        };

        await _dbContext.NotificationDeliveries.AddAsync(delivery, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}