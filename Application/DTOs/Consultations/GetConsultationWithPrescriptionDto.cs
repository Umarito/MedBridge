using System;
using System.Collections.Generic;

public class GetConsultationWithPrescriptionDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public int AppointmentId{get;set;}
    public int DoctorId{get;set;}
    public int PatientId{get;set;}
    public DateTime? StartedAt{get;set;}
    public DateTime? EndedAt{get;set;}
    public int? DurationMinutes{get;set;}
    public ConsultationStatus Status{get;set;}
    public string? DoctorNotes{get;set;}
    public string? Diagnosis{get;set;}
    public string? Recommendations{get;set;}
    public string? VideoRoomId{get;set;}
    public GetPrescriptionDto? Prescription{get;set;}
}
