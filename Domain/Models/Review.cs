

public class Review : BaseEntity
{
    public int DoctorId{get;set;}
    public int PatientId{get;set;}
    public int ConsultationId{get;set;}
    public int Rating{get;set;}
    public string? Comment{get;set;}
    public bool IsAnonymous{get;set;}=false;
    public bool IsModerated{get;set;}=false;
    public Doctor? Doctor{get;set;}
    public Patient? Patient{get;set;}
    public Consultation? Consultation{get;set;}
}