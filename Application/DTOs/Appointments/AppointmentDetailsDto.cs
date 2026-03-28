using System;

public class AppointmentDetailsDto
{
    public int Id{get;set;}
    public int PatientId{get;set;}
    public int DoctorId{get;set;}
    public int? ClinicId{get;set;}
    public int? FamilyMemberId{get;set;}
    public DateTime ScheduledAt{get;set;}
    public AppointmentType Type{get;set;}
    public AppointmentStatus Status{get;set;}
    public string? Reason{get;set;}
    public string? Notes{get;set;}
    public string? CancellationReason{get;set;}
    public decimal Price{get;set;}

    public string? DoctorFirstName{get;set;}
    public string? DoctorLastName{get;set;}
    public string? DoctorMiddleName{get;set;}
    public string? DoctorPhoneNumber{get;set;}
    public string? DoctorEmail{get;set;}
    public string? DoctorAvatarUrl{get;set;}
    public string? DoctorSpecializationNameRus{get;set;}

    public string? PatientFirstName{get;set;}
    public string? PatientLastName{get;set;}
    public string? PatientMiddleName{get;set;}
    public string? PatientPhoneNumber{get;set;}
    public string? PatientEmail{get;set;}
    public string? PatientAvatarUrl{get;set;}

    public string? ClinicName{get;set;}
    public string? ClinicAddress{get;set;}
    public string? ClinicCity{get;set;}
    public string? ClinicPhoneNumber{get;set;}
}
