

public class Consultation : BaseEntity
{
    public int AppointmentId{get;set;}
    public int DoctorId{get;set;}
    public int PatientId{get;set;}
    public DateTime? StartedAt{get;set;}
    public DateTime? EndedAt{get;set;}
    public int? DurationMinutes{get;set;}
    public ConsultationStatus Status{get;set;}=ConsultationStatus.Waiting;
    public string? DoctorNotes{get;set;}
    public string? Diagnosis{get;set;}
    public string? Recommendations{get;set;}
    public string? VideoRoomId{get;set;}
    public Appointment? Appointment{get;set;}
    public Doctor? Doctor{get;set;}
    public Patient? Patient{get;set;}
    public ICollection<Message>? Messages{get;set;}
    public Prescription? Prescription{get;set;}
    public Review? Review{get;set;}
}