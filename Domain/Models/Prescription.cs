
public class Prescription : BaseEntity
{
    public int ConsultationId{get;set;}
    public int DoctorId{get;set;}
    public int PatientId{get;set;}
    public DateTime IssuedAt{get;set;}
    public DateTime ExpiresAt{get;set;}
    public PrescriptionStatus Status{get;set;}=PrescriptionStatus.Active;
    public string? Notes{get;set;}
    public string? QrCode{get;set;}
    public Consultation? Consultation{get;set;}
    public Doctor? Doctor{get;set;}
    public Patient? Patient{get;set;}
    public List<PrescriptionItem>? PrescriptionItems{get;set;}
}