using System;
using System.Collections.Generic;

public class GetDiagnosisWithConsultationDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public int PatientId{get;set;}
    public int? ConsultationId{get;set;}
    public int DoctorId{get;set;}
    public string? IcdCode{get;set;}
    public string Name{get;set;}
    public string? Description{get;set;}
    public DateTime DiagnosedAt{get;set;}
    public DiagnosisStatus Status{get;set;}
    public GetConsultationDto? Consultation{get;set;}
}
