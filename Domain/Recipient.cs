namespace Domain;


public class Recipient {
    public Guid Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string? PhoneNumber { get; private set; }
    
    private Recipient() { }
    
    public Recipient(Guid id, string fullName, string? email, string? phoneNumber) {
        
        // Walidacja danych dotyczących odbiorcy
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name cannot be null or empty");
        
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Recipient has to have at lest e-mail address or phone number.");
        
        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        FullName = fullName.Trim();
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim();
    }

    // Weryfikacja, czy komunikat może zostać wysłany do danej osoby konkretnym kanałem
    public bool CanReceive(NotificationChannel channel)  {
        switch (channel) {
            case NotificationChannel.Email:
                return !string.IsNullOrWhiteSpace(Email);
            case NotificationChannel.Sms:
                return !string.IsNullOrWhiteSpace(PhoneNumber);
            default:
                return false;
            
        }
    }


}