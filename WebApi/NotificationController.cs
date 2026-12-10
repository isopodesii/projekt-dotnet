using Application;
using Domain;
using Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApi;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase {
    private readonly SendNotificationUseCase _sendUseCase;
    private readonly AppDbContext _dbContext;
    private readonly ILogger<NotificationsController> _logger;

    public NotificationsController(
        SendNotificationUseCase sendUseCase,
        AppDbContext dbContext,
        ILogger<NotificationsController> logger) {
        _sendUseCase = sendUseCase;
        _dbContext = dbContext;
        _logger = logger;
    }

    [HttpPost("send")]
    public async Task<IActionResult> Send(
        [FromBody] SendNotificationRequest request,
        CancellationToken cancellationToken) {

        if (request.Channels is null || request.Channels.Count == 0) {
            return BadRequest(new { error = "Musisz wybrać co najmniej jeden kanał (Email lub Sms)." });
        }

        try {
            foreach (var channelName in request.Channels.Distinct(StringComparer.OrdinalIgnoreCase)) {
                if (!Enum.TryParse<NotificationChannel>(channelName, ignoreCase: true, out var channel)) {
                    return BadRequest(new { error = $"Nieznany kanał: {channelName}" });
                }

                _logger.LogInformation("Rozpoczynam wysyłkę powiadomienia kanałem {Channel}", channel);
                await _sendUseCase.ExecuteAsync(channel, request.Body, request.Subject, cancellationToken);
            }

            return Ok(new { message = "Proces wysyłki zakończony. Sprawdź historię dostarczeń." });
        } catch (ArgumentException ex) {
            _logger.LogWarning("Błąd walidacji powiadomienia: {Message}", ex.Message);
            return BadRequest(new { error = ex.Message });
        } catch (InvalidOperationException ex) {
            _logger.LogError(ex, "Błąd konfiguracji kanału wysyłki");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("history")]
    public async Task<ActionResult<IEnumerable<DeliveryHistoryDto>>> GetHistory(
        [FromQuery] string? channel = null,
        [FromQuery] string? status = null,
        CancellationToken cancellationToken = default) {

        var query = _dbContext.NotificationDeliveries
            .AsNoTracking()
            .Include(d => d.Recipient)
            .Include(d => d.Notification)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(channel) &&
            Enum.TryParse<NotificationChannel>(channel, ignoreCase: true, out var parsedChannel)) {
            query = query.Where(d => d.Channel == parsedChannel);
        }

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<NotificationStatus>(status, ignoreCase: true, out var parsedStatus)) {
            query = query.Where(d => d.Status == parsedStatus);
        }

        var history = await query
            .OrderByDescending(d => d.ProcessedAtUtc)
            .Take(100)
            .Select(d => new DeliveryHistoryDto(
                d.Id,
                d.Recipient.FullName,
                d.Channel == NotificationChannel.Email ? d.Recipient.Email : d.Recipient.PhoneNumber,
                d.Channel.ToString(),
                d.Status.ToString(),
                d.Notification.Subject,
                d.Notification.Body,
                d.FailureReason,
                d.ProcessedAtUtc))
            .ToListAsync(cancellationToken);

        return Ok(history);
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(CancellationToken cancellationToken) {
        var stats = await _dbContext.NotificationDeliveries
            .AsNoTracking()
            .GroupBy(d => new { d.Channel, d.Status })
            .Select(g => new {
                Channel = g.Key.Channel.ToString(),
                Status = g.Key.Status.ToString(),
                Count = g.Count()
            })
            .ToListAsync(cancellationToken);

        return Ok(stats);
    }
}

public record SendNotificationRequest(List<string> Channels, string Body, string? Subject);

public record DeliveryHistoryDto(
    Guid Id,
    string RecipientName,
    string? TargetContact,
    string Channel,
    string Status,
    string? Subject,
    string Body,
    string? FailureReason,
    DateTime ProcessedAtUtc);