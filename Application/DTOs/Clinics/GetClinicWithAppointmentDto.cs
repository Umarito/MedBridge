using System;
using System.Collections.Generic;

public class GetClinicWithAppointmentDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public string Name{get;set;}
    public string Address{get;set;}
    public string PhoneNumber{get;set;}
    public string? Email{get;set;}
    public string? Description{get;set;}
    public string? LogoUrl{get;set;}
    public decimal? Latitude{get;set;}
    public decimal? Longitude{get;set;}
    public bool IsVerified{get;set;}
    public bool IsActive{get;set;}
    public string City{get;set;}
    public ICollection<GetAppointmentDto>? Appointments{get;set;}
}
