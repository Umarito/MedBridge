using System;

public class DoctorDto
{
    public int Id{get;set;}
    public string UserId{get;set;}
    public int SpecializationId{get;set;}
    public int? ClinicId{get;set;}
    public decimal ConsultationPrice{get;set;}
    public bool IsAvailableOnline{get;set;}
    public bool IsVerified{get;set;}
    public decimal Rating{get;set;}
    public int TotalReviews{get;set;}
    public int TotalConsultations{get;set;}
    public string FirstName{get;set;}
    public string LastName{get;set;}
    public string? MiddleName{get;set;}
    public string? PhoneNumber{get;set;}
    public string? Email{get;set;}
    public string? AvatarUrl{get;set;}
    public Language Language{get;set;}
    public string? SpecializationNameRus{get;set;}
    public string? ClinicName{get;set;}
    public string? ClinicCity{get;set;}
}
