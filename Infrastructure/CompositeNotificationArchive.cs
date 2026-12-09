using Domain;

namespace Infrastructure;

public class CompositeNotificationArchive : INotificationArchive {
    private readonly IEnumerable<INotificationArchive> _archives;

    public CompositeNotificationArchive(IEnumerable<INotificationArchive> archives) {
        _archives = archives;
    }

    public async Task ArchiveAsync(
        Notification notification,
        Recipient recipient,
        NotificationStatus status,
        string? reason = null,
        CancellationToken cancellationToken = default) {

        foreach (var archive in _archives) {
            await archive.ArchiveAsync(notification, recipient, status, reason, cancellationToken);
        }
    }
}