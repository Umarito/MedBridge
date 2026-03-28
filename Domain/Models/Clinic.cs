

public class Clinic : BaseEntity
{
    public string Name{get;set;}=null!;
    public string Address{get;set;}=null!;
    public string PhoneNumber{get;set;}=null!;
    public string? Email{get;set;}
    public string? Description{get;set;}
    public string? LogoUrl{get;set;}
    public decimal? Latitude{get;set;}
    public decimal? Longitude{get;set;}
    public bool IsVerified{get;set;}=false;
    public bool IsActive{get;set;}=true;
    public string City{get;set;}=null!;
    public ICollection<Doctor>? Doctors{get;set;}
    public ICollection<Appointment>? Appointments{get;set;}
}