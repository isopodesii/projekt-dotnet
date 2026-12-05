using Domain;

namespace Tests;

[TestFixture]
public class NotificationTests {

    [Test]
    public void Constructor_WhenBodyIsEmptyOrWhiteSpace_ThrowsArgumentException() {
        Assert.Throws<ArgumentException>(() =>
            new Notification(NotificationChannel.Sms, "   "));
    }

    [Test]
    public void Constructor_WhenEmailWithoutSubject_ThrowsArgumentException() {
        Assert.Throws<ArgumentException>(() =>
            new Notification(NotificationChannel.Email, "Treść wiadomości", subject: null));
    }

    [Test]
    public void Constructor_WhenSmsWithSubject_SetsSubjectToNullAndTrimsBody() {
        var notification = new Notification(
            NotificationChannel.Sms,
            "  Kod: 1234  ",
            subject: "Ignorowany temat");

        Assert.That(notification.Channel, Is.EqualTo(NotificationChannel.Sms));
        Assert.That(notification.Status, Is.EqualTo(NotificationStatus.Pending));
        Assert.That(notification.Body, Is.EqualTo("Kod: 1234"));
        Assert.That(notification.Subject, Is.Null);
        Assert.That(notification.Id, Is.Not.EqualTo(Guid.Empty));
    }

    [Test]
    public void Constructor_WhenEmailWithValidSubjectAndBody_TrimsBoth() {
        var notification = new Notification(
            NotificationChannel.Email,
            "  Treść maila  ",
            "  Temat maila  ");

        Assert.That(notification.Subject, Is.EqualTo("Temat maila"));
        Assert.That(notification.Body, Is.EqualTo("Treść maila"));
        Assert.That(notification.Status, Is.EqualTo(NotificationStatus.Pending));
    }

    [Test]
    public void MarkAsSentAndMarkAsFailed_UpdateStatus() {
        var notification = new Notification(NotificationChannel.Sms, "Treść");

        notification.MarkAsSent();
        Assert.That(notification.Status, Is.EqualTo(NotificationStatus.Sent));

        notification.MarkAsFailed();
        Assert.That(notification.Status, Is.EqualTo(NotificationStatus.Failed));
    }
}