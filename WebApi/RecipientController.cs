using Domain;
using Microsoft.AspNetCore.Mvc;

namespace WebApi;

[ApiController]
[Route("api/[controller]")]
public class RecipientsController : ControllerBase {
    private readonly IRecipientRepository _recipientRepository;
    private readonly ILogger<RecipientsController> _logger;

    public RecipientsController(
        IRecipientRepository recipientRepository,
        ILogger<RecipientsController> logger) {
        _recipientRepository = recipientRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RecipientDto>>> GetAll(CancellationToken cancellationToken) {
        var recipients = await _recipientRepository.GetAllAsync(cancellationToken);

        var result = recipients.Select(r => new RecipientDto(
            r.Id,
            r.FullName,
            r.Email,
            r.PhoneNumber));

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<RecipientDto>> Create(
        [FromBody] CreateRecipientRequest request,
        CancellationToken cancellationToken) {
        try {
            var recipient = new Recipient(
                Guid.NewGuid(),
                request.FullName,
                request.Email ?? string.Empty,
                request.PhoneNumber);

            await _recipientRepository.AddAsync(recipient, cancellationToken);
            _logger.LogInformation("Dodano nowego odbiorcę: {FullName} ({Id})", recipient.FullName, recipient.Id);

            var dto = new RecipientDto(recipient.Id, recipient.FullName, recipient.Email, recipient.PhoneNumber);
            return CreatedAtAction(nameof(GetAll), new { id = recipient.Id }, dto);
        } catch (ArgumentException ex) {
            _logger.LogWarning("Nieprawidłowe dane odbiorcy: {Message}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
    }
}

public record RecipientDto(Guid Id, string FullName, string? Email, string? PhoneNumber);
public record CreateRecipientRequest(string FullName, string? Email, string? PhoneNumber);