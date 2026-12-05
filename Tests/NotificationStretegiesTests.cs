using Application;
using Domain;

namespace Tests;

[TestFixture]
public class NotificationStrategiesTests {

    [Test]
    public void EmailStrategy_WhenRecipientHasEmail_ReturnsSuccess() {
        var strategy = new EmailNotificationStrategy();
        var notification = new Notification(NotificationChannel.Email, "Treść", "Temat");
        var recipient = new Recipient(Guid.NewGuid(), "Anna Nowak", "anna@example.com", null);

        var result = strategy.SendForRecipient(notification, recipient);

        Assert.That(result.Success, Is.True);
        Assert.That(result.FailureReason, Is.Null);
    }

    [Test]
    public void EmailStrategy_WhenRecipientHasNoEmail_ReturnsFailureWithReason() {
        var strategy = new EmailNotificationStrategy();
        var notification = new Notification(NotificationChannel.Email, "Treść", "Temat");
        var recipient = new Recipient(Guid.NewGuid(), "Jan Kowalski", string.Empty, "+48500600700");

        var result = strategy.SendForRecipient(notification, recipient);

        Assert.That(result.Success, Is.False);
        Assert.That(result.FailureReason, Is.Not.Null.And.Not.Empty);
    }

    [Test]
    public void SmsStrategy_WhenRecipientHasPhoneNumber_ReturnsSuccess() {
        var strategy = new SmsNotificationStrategy();
        var notification = new Notification(NotificationChannel.Sms, "Treść SMS");
        var recipient = new Recipient(Guid.NewGuid(), "Jan Kowalski", string.Empty, "+48500600700");

        var result = strategy.SendForRecipient(notification, recipient);

        Assert.That(result.Success, Is.True);
        Assert.That(result.FailureReason, Is.Null);
    }

    [Test]
    public void SmsStrategy_WhenRecipientHasNoPhoneNumber_ReturnsFailureWithReason() {
        var strategy = new SmsNotificationStrategy();
        var notification = new Notification(NotificationChannel.Sms, "Treść SMS");
        var recipient = new Recipient(Guid.NewGuid(), "Anna Nowak", "anna@example.com", null);

        var result = strategy.SendForRecipient(notification, recipient);

        Assert.That(result.Success, Is.False);
        Assert.That(result.FailureReason, Is.Not.Null.And.Not.Empty);
    }
}