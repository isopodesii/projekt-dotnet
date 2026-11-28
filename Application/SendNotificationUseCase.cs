using Domain;

namespace Application;

public class SendNotificationUseCase {
    private readonly IRecipientRepository _recipientRepository;
    private readonly IReadOnlyDictionary<NotificationChannel, INotificationSender> _senders;

    public SendNotificationUseCase(IRecipientRepository recipientRepository, 
        IEnumerable<INotificationSender> senders) {
        _recipientRepository = recipientRepository;
        _senders = senders.ToDictionary(s => s.Channel);
    }

    public async Task ExecuteAsync(NotificationChannel channel, string body, string? subject = null,
        CancellationToken cancellationToken = default) {

        if (!_senders.TryGetValue(channel, out var sender))
            throw new InvalidOperationException($"No notification sender registered for channel {channel}.");

        var notification = new Notification(channel, body, subject);
        var recipients = await _recipientRepository.GetAllAsync(cancellationToken);

        foreach (var recipient in recipients) {
            await sender.SendAsync(notification, recipient, cancellationToken);
        }
    }
}