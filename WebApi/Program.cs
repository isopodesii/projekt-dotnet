using Application;
using Domain;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace WebApi;

public class Program {
    public static async Task Main(string[] args) {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Services.AddControllers();
        
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
        
        builder.Services.AddScoped<IRecipientRepository, EfRecipientRepository>();
        builder.Services.AddScoped<EfNotificationArchive>();
        builder.Services.AddSingleton<FileNotificationArchive>(_ =>
            new FileNotificationArchive("notifications_archive.log"));

        builder.Services.AddScoped<INotificationArchive>(sp =>
            new CompositeNotificationArchive([
                sp.GetRequiredService<EfNotificationArchive>(),
                sp.GetRequiredService<FileNotificationArchive>()
            ]));
        
        builder.Services.AddScoped<INotificationSender, EmailNotificationStrategy>();
        builder.Services.AddScoped<INotificationSender, SmsNotificationStrategy>();
        builder.Services.AddScoped<SendNotificationUseCase>();
        
        var app = builder.Build();
        
        using (var scope = app.Services.CreateScope()) {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await DbSeeder.SeedAsync(dbContext);
        }

        app.MapControllers();
        app.Run();
    }
}