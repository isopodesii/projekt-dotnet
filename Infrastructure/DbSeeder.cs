using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public static class DbSeeder {
    public static async Task SeedAsync(AppDbContext dbContext) {
        if (await dbContext.Recipients.AnyAsync()) {
            return;
        }

        var recipients = new List<Recipient> {
            new(Guid.NewGuid(), "Anna Nowak", "jupitermaria123@gmail.com", "+48500100200"),
            new(Guid.NewGuid(), "Jan Kowalski", "ritsukasukabe05@gmail.com", null),
            new(Guid.NewGuid(), "Maria Wiśniewska", string.Empty, "+48600300400"),
            new(Guid.NewGuid(), "Piotr Zieliński", "irlswot.student@gmail.com", "+48700500600")
        };

        await dbContext.Recipients.AddRangeAsync(recipients);
        await dbContext.SaveChangesAsync();
    }
}