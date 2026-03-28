

public class MedicalRecord : BaseEntity
{
    public int PatientId{get;set;}
    public string Title{get;set;}=null!;
    public MedicalRecordType Type{get;set;}
    public string? Description{get;set;}
    public string? FileUrl{get;set;}
    public long? FileSize{get;set;}
    public string? MimeType{get;set;}
    public DateTime RecordDate{get;set;}
    public int? DoctorId{get;set;}
    public int? ConsultationId{get;set;}
    public bool IsSharedWithDoctor{get;set;}=false;
    public Patient? Patient{get;set;}
    public Doctor? Doctor{get;set;}
    public Consultation? Consultation{get;set;}
}