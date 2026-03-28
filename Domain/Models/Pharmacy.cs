

public class Pharmacy : BaseEntity
{
    public string Name{get;set;}=null!;
    public string Address{get;set;}=null!;
    public string City{get;set;}=null!;
    public string PhoneNumber{get;set;}=null!;
    public string? WorkingHours{get;set;}
    public decimal? Latitude{get;set;}
    public decimal? Longitude{get;set;}
    public bool IsActive{get;set;}=true;
    public bool IsVerified{get;set;}=false;
    public ICollection<PharmacyDrug>? PharmacyDrugs{get;set;}
}