using Domain;

namespace Tests;

[TestFixture]
public class RecipientTests {

    [Test]
    public void Constructor_WhenFullNameIsWhiteSpace_ThrowsArgumentException() {
        Assert.Throws<ArgumentException>(() =>
            new Recipient(Guid.NewGuid(), "   ", "anna@example.com", null));
    }

    [Test]
    public void Constructor_WhenEmailAndPhoneNumberAreMissing_ThrowsArgumentException() {
        Assert.Throws<ArgumentException>(() =>
            new Recipient(Guid.NewGuid(), "Anna Nowak", string.Empty, null));
    }

    [Test]
    public void Constructor_WhenEmailAndPhoneNumberAreWhiteSpace_ThrowsArgumentException() {
        Assert.Throws<ArgumentException>(() =>
            new Recipient(Guid.NewGuid(), "Anna Nowak", "   ", "  \t  "));
    }

    [Test]
    public void Constructor_WhenIdIsEmpty_GeneratesNewNonEmptyGuid() {
        var recipient = new Recipient(Guid.Empty, "Anna Nowak", "anna@example.com", null);

        Assert.That(recipient.Id, Is.Not.EqualTo(Guid.Empty));
    }

    [Test]
    public void Constructor_WhenValidDataWithWhitespace_TrimsFieldsAndNormalizesEmptyContacts() {
        var id = Guid.NewGuid();

        var recipient = new Recipient(
            id,
            "  Anna Nowak  ",
            "  anna@example.com  ",
            "   ");

        Assert.That(recipient.Id, Is.EqualTo(id));
        Assert.That(recipient.FullName, Is.EqualTo("Anna Nowak"));
        Assert.That(recipient.Email, Is.EqualTo("anna@example.com"));
        Assert.That(recipient.PhoneNumber, Is.Null);
    }

    [Test]
    public void CanReceive_ChecksAvailabilityPerChannel() {
        var emailOnly = new Recipient(Guid.NewGuid(), "Anna Nowak", "anna@example.com", null);
        var smsOnly = new Recipient(Guid.NewGuid(), "Jan Kowalski", string.Empty, "+48500600700");

        Assert.That(emailOnly.CanReceive(NotificationChannel.Email), Is.True);
        Assert.That(emailOnly.CanReceive(NotificationChannel.Sms), Is.False);

        Assert.That(smsOnly.CanReceive(NotificationChannel.Sms), Is.True);
        Assert.That(smsOnly.CanReceive(NotificationChannel.Email), Is.False);
    }
}