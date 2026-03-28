using System;
using System.Collections.Generic;

public class GetDoctorWithDoctorScheduleDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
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
    public ICollection<GetDoctorScheduleDto>? DoctorSchedules{get;set;}
}
