using System;
using System.Collections.Generic;

public class GetPharmacyWithPharmacyDrugDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public string Name{get;set;}
    public string Address{get;set;}
    public string City{get;set;}
    public string PhoneNumber{get;set;}
    public string? WorkingHours{get;set;}
    public decimal? Latitude{get;set;}
    public decimal? Longitude{get;set;}
    public bool IsActive{get;set;}
    public bool IsVerified{get;set;}
    public ICollection<GetPharmacyDrugDto>? PharmacyDrugs{get;set;}
}
