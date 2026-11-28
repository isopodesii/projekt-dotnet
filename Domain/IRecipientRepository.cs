namespace Domain;

// Pobieranie i zapisywanie odbiorców w bazie danych
public interface IRecipientRepository {
    // Asynchroniczne pobranie odbiorcy za pomocą ID
    Task<Recipient?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    // Asynchroniczne pobranie wszystkich odbiorców
    Task<IReadOnlyList<Recipient>> GetAllAsync(CancellationToken cancellationToken = default);
    
    // Asynchroniczne dodanie odbiorcy
    Task AddAsync(Recipient recipient, CancellationToken cancellationToken = default);
}
