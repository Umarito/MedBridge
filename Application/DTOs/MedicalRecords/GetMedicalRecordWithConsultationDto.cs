using System;
using System.Collections.Generic;

public class GetMedicalRecordWithConsultationDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public int PatientId{get;set;}
    public string Title{get;set;}
    public MedicalRecordType Type{get;set;}
    public string? Description{get;set;}
    public string? FileUrl{get;set;}
    public long? FileSize{get;set;}
    public string? MimeType{get;set;}
    public DateTime RecordDate{get;set;}
    public int? DoctorId{get;set;}
    public int? ConsultationId{get;set;}
    public bool IsSharedWithDoctor{get;set;}
    public GetConsultationDto? Consultation{get;set;}
}
