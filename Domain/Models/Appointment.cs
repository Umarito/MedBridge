

public class Appointment : BaseEntity
{
    public int PatientId{get;set;}
    public int DoctorId{get;set;}
    public int? ClinicId{get;set;}
    public int? FamilyMemberId{get;set;}
    public DateTime ScheduledAt{get;set;}
    public AppointmentType Type{get;set;}
    public AppointmentStatus Status{get;set;}=AppointmentStatus.Pending;
    public string? Reason{get;set;}
    public string? Notes{get;set;}
    public string? CancellationReason{get;set;}
    public decimal Price{get;set;}
    public Patient? Patient{get;set;}
    public Doctor? Doctor{get;set;}
    public Clinic? Clinic{get;set;}
    public FamilyMember? FamilyMember{get;set;}
    public Consultation? Consultation{get;set;}
    public Payment? Payment{get;set;}
}