using System;
using System.Collections.Generic;

public class GetAppointmentWithConsultationDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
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
    public GetConsultationDto? Consultation{get;set;}
}
