using System;

public class PatientWithUserDto
{
    public int Id{get;set;}
    public string UserId{get;set;}
    public BloodType? BloodType{get;set;}
    public decimal? Height{get;set;}
    public decimal? Weight{get;set;}
    public string? Allergies{get;set;}
    public string? ChronicDiseases{get;set;}
    public string? EmergencyContactName{get;set;}
    public string? EmergencyContactPhone{get;set;}
    public bool IsMigrantFamilyMember{get;set;}

    public string? FirstName{get;set;}
    public string? LastName{get;set;}
    public string? MiddleName{get;set;}
    public DateTime? DateOfBirth{get;set;}
    public Gender Gender{get;set;}
    public string? PhoneNumber{get;set;}
    public string? Email{get;set;}
    public string? AvatarUrl{get;set;}
    public UserRole Role{get;set;}
    public Language Language{get;set;}
    public bool IsActive{get;set;}
    public bool IsPhoneVerified{get;set;}
}
