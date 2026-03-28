using System;

public class InsertAppointmentDto
{
    public int PatientId{get;set;}
    public int DoctorId{get;set;}
    public int? ClinicId{get;set;}
    public int? FamilyMemberId{get;set;}
    public DateTime ScheduledAt{get;set;}
    public AppointmentType Type{get;set;}
    public string? Reason{get;set;}
    public string? Notes{get;set;}
    public decimal Price{get;set;}
}