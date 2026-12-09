using Domain;

namespace Infrastructure;

public class FileNotificationArchive : INotificationArchive {
    private readonly string _filePath;

    public FileNotificationArchive(string filePath = "notifications_archive.log") {
        _filePath = filePath;
    }

    public async Task ArchiveAsync(
        Notification notification,
        Recipient recipient,
        NotificationStatus status,
        string? reason = null,
        CancellationToken cancellationToken = default) {

        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss 'UTC'");
        var contact = notification.Channel == NotificationChannel.Email
            ? recipient.Email ?? "brak e-maila"
            : recipient.PhoneNumber ?? "brak telefonu";
        var reasonPart = string.IsNullOrWhiteSpace(reason) ? string.Empty : $" | Powód: {reason}";

        var line = $"[{timestamp}] [{notification.Channel}] [{status}] " +
                   $"Odbiorca: {recipient.FullName} ({contact}) | " +
                   $"Treść: \"{notification.Body}\"{reasonPart}{Environment.NewLine}";

        await File.AppendAllTextAsync(_filePath, line, cancellationToken);
    }
}