using Domain;

namespace Application;

public class SendNotificationUseCase {
    private readonly IRecipientRepository _recipientRepository;
    private readonly INotificationArchive _archive;
    private readonly IReadOnlyDictionary<NotificationChannel, INotificationSender> _senders;

    public SendNotificationUseCase(IRecipientRepository recipientRepository, 
        IEnumerable<INotificationSender> senders, INotificationArchive archive) {
        _recipientRepository = recipientRepository;
        _archive = archive;
        _senders = senders.ToDictionary(s => s.Channel);
    }

    public async Task ExecuteAsync(NotificationChannel channel, string body, string? subject = null,
        CancellationToken cancellationToken = default) {

        if (!_senders.TryGetValue(channel, out var sender))
            throw new InvalidOperationException($"No notification sender registered for channel {channel}.");

        var notification = new Notification(channel, body, subject);
        var recipients = await _recipientRepository.GetAllAsync(cancellationToken);

        foreach (var recipient in recipients) {
            SendResult result = sender switch {
                EmailNotificationStrategy emailStrategy => emailStrategy.SendForRecipient(notification, recipient),
                SmsNotificationStrategy smsStrategy => smsStrategy.SendForRecipient(notification, recipient),
                _ => throw new InvalidOperationException($"There is no such strategy.")
            };

            var status = result.Success ? NotificationStatus.Sent : NotificationStatus.Failed;

            if (!result.Success) {
                Console.WriteLine($"[LOG] Sending failed to {recipient.FullName} " +
                                  $"(Id: {recipient.Id}) - reason: {result.FailureReason}");
            }

            await _archive.ArchiveAsync(notification, recipient, status, result.FailureReason, cancellationToken);
        }
    }
}