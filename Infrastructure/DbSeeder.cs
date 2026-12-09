using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public static class DbSeeder {
    public static async Task SeedAsync(AppDbContext dbContext) {
        if (await dbContext.Recipients.AnyAsync()) {
            return;
        }

        var recipients = new List<Recipient> {
            new(Guid.NewGuid(), "Anna Nowak", "anna.nowak@example.com", "+48500100200"),
            new(Guid.NewGuid(), "Jan Kowalski", "jan.kowalski@example.com", null),
            new(Guid.NewGuid(), "Maria Wiśniewska", string.Empty, "+48600300400"),
            new(Guid.NewGuid(), "Piotr Zieliński", "piotr.zielinski@example.com", "+48700500600")
        };

        await dbContext.Recipients.AddRangeAsync(recipients);
        await dbContext.SaveChangesAsync();
    }
}