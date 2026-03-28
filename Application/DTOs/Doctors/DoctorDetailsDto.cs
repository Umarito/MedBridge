using System;

public class DoctorDetailsDto
{
    public int Id{get;set;}
    public string UserId{get;set;}
    public int SpecializationId{get;set;}
    public int? ClinicId{get;set;}
    public string LicenseNumber{get;set;}
    public int ExperienceYears{get;set;}
    public string Education{get;set;}
    public string? About{get;set;}
    public decimal ConsultationPrice{get;set;}
    public bool IsAvailableOnline{get;set;}
    public bool IsVerified{get;set;}
    public decimal Rating{get;set;}
    public int TotalReviews{get;set;}
    public int TotalConsultations{get;set;}

    public string FirstName{get;set;}
    public string LastName{get;set;}
    public string? MiddleName{get;set;}
    public DateTime? DateOfBirth{get;set;}
    public Gender Gender{get;set;}
    public string? PhoneNumber{get;set;}
    public string? Email{get;set;}
    public string? AvatarUrl{get;set;}
    public UserRole Role{get;set;}
    public Language Language{get;set;}
    public bool UserIsActive{get;set;}
    public bool IsPhoneVerified{get;set;}

    public string? SpecializationNameRus{get;set;}
    public string? SpecializationNameTj{get;set;}
    public string? SpecializationNameUz{get;set;}
    public string? SpecializationIconUrl{get;set;}
    public bool? SpecializationIsActive{get;set;}

    public string? ClinicName{get;set;}
    public string? ClinicAddress{get;set;}
    public string? ClinicPhoneNumber{get;set;}
    public string? ClinicEmail{get;set;}
    public string? ClinicDescription{get;set;}
    public string? ClinicLogoUrl{get;set;}
    public decimal? ClinicLatitude{get;set;}
    public decimal? ClinicLongitude{get;set;}
    public bool? ClinicIsVerified{get;set;}
    public bool? ClinicIsActive{get;set;}
    public string? ClinicCity{get;set;}
}
