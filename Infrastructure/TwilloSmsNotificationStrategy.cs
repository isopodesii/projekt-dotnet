using System.Net.Http.Headers;
using System.Text;
using Domain;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure;

public class TwilioSmsNotificationStrategy : INotificationSender {
    private readonly HttpClient _httpClient;
    private readonly SmsSettings _settings;
    private readonly ILogger<TwilioSmsNotificationStrategy> _logger;

    public TwilioSmsNotificationStrategy(
        HttpClient httpClient,
        IOptions<SmsSettings> settings,
        ILogger<TwilioSmsNotificationStrategy> logger) {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;
    }

    public NotificationChannel Channel => NotificationChannel.Sms;

    public async Task<SendResult> SendAsync(
        Notification notification,
        Recipient recipient,
        CancellationToken cancellationToken = default) {

        if (!recipient.CanReceive(NotificationChannel.Sms)) {
            return new SendResult(false, "No phone number.");
        }

        if (string.IsNullOrWhiteSpace(_settings.AccountSid) ||
            string.IsNullOrWhiteSpace(_settings.AuthToken) ||
            string.IsNullOrWhiteSpace(_settings.FromNumber)) {
            return new SendResult(false, "SMS gateway credentials are not configured.");
        }

        try {
            var url = $"https://api.twilio.com/2010-04-01/Accounts/{_settings.AccountSid}/Messages.json";

            var authBytes = Encoding.ASCII.GetBytes($"{_settings.AccountSid}:{_settings.AuthToken}");
            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authBytes));

            request.Content = new FormUrlEncodedContent(new Dictionary<string, string> {
                ["To"] = recipient.PhoneNumber!,
                ["From"] = _settings.FromNumber,
                ["Body"] = notification.Body
            });

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode) {
                _logger.LogWarning("[SMS/Twilio] Błąd wysyłki do {Recipient} ({Phone}): {Response}",
                    recipient.FullName, recipient.PhoneNumber, responseBody);
                return new SendResult(false, $"Twilio error ({(int)response.StatusCode})");
            }

            _logger.LogInformation("[SMS/Twilio] Wysłano SMS do {Recipient} ({Phone})",
                recipient.FullName, recipient.PhoneNumber);
            return new SendResult(true, null);
        } catch (Exception ex) {
            _logger.LogError(ex, "[SMS/Twilio] Wyjątek podczas wysyłki SMS do {Phone}", recipient.PhoneNumber);
            return new SendResult(false, $"SMS HTTP error: {ex.Message}");
        }
    }
}