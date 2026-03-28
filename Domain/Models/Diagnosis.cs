

public class Diagnosis : BaseEntity
{
    public int PatientId{get;set;}
    public int? ConsultationId{get;set;}
    public int DoctorId{get;set;}
    public string? IcdCode{get;set;}
    public string Name{get;set;}=null!;
    public string? Description{get;set;}
    public DateTime DiagnosedAt{get;set;}
    public DiagnosisStatus Status{get;set;}=DiagnosisStatus.Active;
    public Patient? Patient{get;set;}
    public Consultation? Consultation{get;set;}
    public Doctor? Doctor{get;set;}
}