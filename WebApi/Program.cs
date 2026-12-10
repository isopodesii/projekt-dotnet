using Application;
using Domain;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace WebApi;

public class Program {
    public static async Task Main(string[] args) {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();

        // CORS dla frontendu w Angularze (http://localhost:4200)
        builder.Services.AddCors(options => {
            options.AddPolicy("AngularClient", policy => {
                policy.WithOrigins("http://localhost:4200")
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        // Konfiguracja SMTP i SMS (Twilio)
        builder.Services.Configure<EmailSettings>(
            builder.Configuration.GetSection("EmailSettings"));
        builder.Services.Configure<SmsSettings>(
            builder.Configuration.GetSection("SmsSettings"));

        // Baza danych PostgreSQL
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

        // Repozytorium i archiwa (PostgreSQL + Plik)
        builder.Services.AddScoped<IRecipientRepository, EfRecipientRepository>();
        builder.Services.AddScoped<EfNotificationArchive>();
        builder.Services.AddSingleton<FileNotificationArchive>(_ =>
            new FileNotificationArchive("notifications_archive.log"));

        builder.Services.AddScoped<INotificationArchive>(sp =>
            new CompositeNotificationArchive([
                sp.GetRequiredService<EfNotificationArchive>(),
                sp.GetRequiredService<FileNotificationArchive>()
            ]));

        // Strategie wysyłki (prawdziwe SMTP dla e-maili + Twilio dla SMS)
        builder.Services.AddScoped<INotificationSender, SmtpEmailNotificationStrategy>();
        builder.Services.AddScoped<INotificationSender, SmsNotificationStrategy>();
        //builder.Services.AddHttpClient<TwilioSmsNotificationStrategy>();
        //builder.Services.AddScoped<INotificationSender>(sp =>
           // sp.GetRequiredService<TwilioSmsNotificationStrategy>());

        builder.Services.AddScoped<SendNotificationUseCase>();

        var app = builder.Build();

        // Automatyczne zasilenie bazy startowymi odbiorcami
        using (var scope = app.Services.CreateScope()) {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await DbSeeder.SeedAsync(dbContext);
        }

        app.UseCors("AngularClient");
        app.MapControllers();
        await app.RunAsync();
    }
}