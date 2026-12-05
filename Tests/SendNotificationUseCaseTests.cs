using Application;
using Domain;

namespace Tests;

[TestFixture]
public class SendNotificationUseCaseTests {

    [Test]
    public async Task ExecuteAsync_WhenOneRecipientMissesEmail_SendsToOthersAndArchivesAll() {
        var validRecipient = new Recipient(Guid.NewGuid(), "Anna Nowak", "anna@example.com", null);
        var missingEmailRecipient = new Recipient(Guid.NewGuid(), "Jan Kowalski", string.Empty, "+48500600700");

        var repository = new FakeRecipientRepository([validRecipient, missingEmailRecipient]);
        var archive = new FakeNotificationArchive();
        var useCase = new SendNotificationUseCase(
            repository,
            [new EmailNotificationStrategy(), new SmsNotificationStrategy()],
            archive);

        await useCase.ExecuteAsync(
            NotificationChannel.Email,
            body: "Ważna informacja",
            subject: "Komunikat");

        Assert.That(archive.Entries, Has.Count.EqualTo(2));

        Assert.That(archive.Entries[0].RecipientId, Is.EqualTo(validRecipient.Id));
        Assert.That(archive.Entries[0].Status, Is.EqualTo(NotificationStatus.Sent));
        Assert.That(archive.Entries[0].Reason, Is.Null);

        Assert.That(archive.Entries[1].RecipientId, Is.EqualTo(missingEmailRecipient.Id));
        Assert.That(archive.Entries[1].Status, Is.EqualTo(NotificationStatus.Failed));
        Assert.That(archive.Entries[1].Reason, Is.Not.Null.And.Not.Empty);
    }

    [Test]
    public void ExecuteAsync_WhenChannelStrategyNotRegistered_ThrowsInvalidOperationException() {
        var repository = new FakeRecipientRepository([]);
        var archive = new FakeNotificationArchive();
        var useCase = new SendNotificationUseCase(
            repository,
            [new SmsNotificationStrategy()],
            archive);

        Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await useCase.ExecuteAsync(
                NotificationChannel.Email,
                body: "Treść",
                subject: "Temat"));
    }

    private sealed class FakeRecipientRepository(IReadOnlyList<Recipient> recipients) : IRecipientRepository {
        public Task<Recipient?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(recipients.FirstOrDefault(r => r.Id == id));

        public Task<IReadOnlyList<Recipient>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(recipients);

        public Task AddAsync(Recipient recipient, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }

    private sealed record ArchiveEntry(Guid RecipientId, NotificationStatus Status, string? Reason);

    private sealed class FakeNotificationArchive : INotificationArchive {
        public List<ArchiveEntry> Entries { get; } = [];

        public Task ArchiveAsync(
            Notification notification,
            Recipient recipient,
            NotificationStatus status,
            string? reason = null,
            CancellationToken cancellationToken = default) {
            Entries.Add(new ArchiveEntry(recipient.Id, status, reason));
            return Task.CompletedTask;
        }
    }
}