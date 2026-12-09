using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class EfRecipientRepository : IRecipientRepository {
    private readonly AppDbContext _dbContext;

    public EfRecipientRepository(AppDbContext dbContext) {
        _dbContext = dbContext;
    }

    public async Task<Recipient?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) {
        return await _dbContext.Recipients
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Recipient>> GetAllAsync(CancellationToken cancellationToken = default) {
        return await _dbContext.Recipients
            .AsNoTracking()
            .OrderBy(r => r.FullName)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Recipient recipient, CancellationToken cancellationToken = default) {
        await _dbContext.Recipients.AddAsync(recipient, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}