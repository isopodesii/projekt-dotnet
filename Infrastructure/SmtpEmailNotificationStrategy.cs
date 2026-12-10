using Application;
using Domain;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MailKit;
using MimeKit;
using SendResult = Domain.SendResult;

namespace Infrastructure;

public class SmtpEmailNotificationStrategy : INotificationSender {
    private readonly EmailSettings _settings;
    private readonly ILogger<SmtpEmailNotificationStrategy> _logger;

    public SmtpEmailNotificationStrategy(
        IOptions<EmailSettings> settings,
        ILogger<SmtpEmailNotificationStrategy> logger) {
        _settings = settings.Value;
        _logger = logger;
    }

    public NotificationChannel Channel => NotificationChannel.Email;

    public async Task<SendResult> SendAsync(
        Notification notification,
        Recipient recipient,
        CancellationToken cancellationToken = default) {

        if (!recipient.CanReceive(NotificationChannel.Email)) {
            return new SendResult(false, "No e-mail address.");
        }

        if (string.IsNullOrWhiteSpace(notification.Subject)) {
            return new SendResult(false, "No subject.");
        }

        try {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
            message.To.Add(new MailboxAddress(recipient.FullName, recipient.Email));
            message.Subject = notification.Subject;
            message.Body = new TextPart("plain") { Text = notification.Body };

            using var client = new SmtpClient();
            await client.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort, SecureSocketOptions.StartTls, cancellationToken);
            await client.AuthenticateAsync(_settings.Username, _settings.Password, cancellationToken);
            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            _logger.LogInformation("[SMTP] Wysłano e-mail do {Recipient} ({Email})", recipient.FullName, recipient.Email);
            return new SendResult(true, null);
        } catch (Exception ex) {
            _logger.LogError(ex, "[SMTP] Błąd wysyłki e-maila do {Email}", recipient.Email);
            return new SendResult(false, $"SMTP error: {ex.Message}");
        }
    }
}