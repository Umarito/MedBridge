public class Doctor : BaseEntity
{
    public string UserId{get;set;}=null!;
    public int SpecializationId{get;set;}
    public int? ClinicId{get;set;}
    public string LicenseNumber{get;set;}=null!;
    public int ExperienceYears{get;set;}=0;
    public string Education{get;set;}=null!;
    public string? About{get;set;}
    public decimal ConsultationPrice{get;set;}
    public bool IsAvailableOnline{get;set;}=true;
    public bool IsVerified{get;set;}=false;
    public decimal Rating{get;set;}=0;
    public int TotalReviews{get;set;}=0;
    public int TotalConsultations{get;set;}=0;
    public ApplicationUser? User{get;set;}
    public Specialization? Specialization{get;set;}
    public Clinic? Clinic{get;set;}
    public ICollection<DoctorSchedule>? DoctorSchedules{get;set;}
    public ICollection<Appointment>? Appointments{get;set;}
    public ICollection<Consultation>? Consultations{get;set;}
    public ICollection<Prescription>? Prescriptions{get;set;}
    public ICollection<MedicalRecord>? MedicalRecords{get;set;}
    public ICollection<Diagnosis>? Diagnoses{get;set;}
    public ICollection<Review>? Reviews{get;set;}
}