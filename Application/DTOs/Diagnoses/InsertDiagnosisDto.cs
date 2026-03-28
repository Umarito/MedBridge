using System;

public class InsertDiagnosisDto
{
    public int PatientId{get;set;}
    public int? ConsultationId{get;set;}
    public int DoctorId{get;set;}
    public string? IcdCode{get;set;}
    public string Name{get;set;}
    public string? Description{get;set;}
    public DateTime DiagnosedAt{get;set;}
}