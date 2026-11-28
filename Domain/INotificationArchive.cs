namespace Domain;

// Zapisywanie wysłanych komunikatów do pliku archiwalnego
public interface INotificationArchive {
    // Asynchroniczna archiwizacja wiadomości oraz odbiorców w pliku
    Task ArchiveAsync(Notification notification, Recipient recipient, CancellationToken cancellationToken= default);
}