using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Recipient> Recipients => Set<Recipient>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationDelivery> NotificationDeliveries => Set<NotificationDelivery>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Recipient>(entity => {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.FullName).IsRequired().HasMaxLength(200);
            entity.Property(r => r.Email).HasMaxLength(255);
            entity.Property(r => r.PhoneNumber).HasMaxLength(30);
        });

        modelBuilder.Entity<Notification>(entity => {
            entity.HasKey(n => n.Id);
            entity.Property(n => n.Body).IsRequired();
            entity.Property(n => n.Subject).HasMaxLength(255);
            entity.Property(n => n.Channel).HasConversion<string>();
            entity.Property(n => n.Status).HasConversion<string>();
        });

        modelBuilder.Entity<NotificationDelivery>(entity => {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Channel).HasConversion<string>();
            entity.Property(d => d.Status).HasConversion<string>();
            entity.Property(d => d.FailureReason).HasMaxLength(500);

            entity.HasOne(d => d.Notification)
                .WithMany()
                .HasForeignKey(d => d.NotificationId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Recipient)
                .WithMany()
                .HasForeignKey(d => d.RecipientId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}