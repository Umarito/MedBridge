
using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser
{
    public string FirstName{get;set;}=null!;
    public string LastName{get;set;}=null!;
    public string? MiddleName{get;set;}
    // public string PhoneNumber{get;set;}=null!;
    // public string? Email{get;set;}
    // public string PasswordHash{get;set;}=null!;
    public DateTime? DateOfBirth{get;set;}
    public Gender Gender{get;set;}
    public string? AvatarUrl{get;set;}
    public UserRole Role{get;set;}
    public Language Language{get;set;}=Language.Russian;
    public bool IsActive{get;set;}=true;
    public bool IsPhoneVerified{get;set;}=false;
    public ICollection<Patient>? Patients{get;set;}
    public Doctor? Doctor{get;set;}
    public ICollection<Appointment>? Appointments{get;set;}
    public ICollection<Consultation>? Consultations{get;set;}
    public ICollection<Message>? Messages{get;set;}
    public ICollection<Review>? Reviews{get;set;}
    public ICollection<Payment>? Payments{get;set;}
    public ICollection<Notification>? Notifications{get;set;}
}
