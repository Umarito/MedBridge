
public class Patient : BaseEntity
{
    public string UserId{get;set;}=null!;
    public BloodType? BloodType{get;set;}
    public decimal? Height{get;set;}
    public decimal? Weight{get;set;}
    public string? Allergies{get;set;}
    public string? ChronicDiseases{get;set;}
    public string? EmergencyContactName{get;set;}
    public string? EmergencyContactPhone{get;set;}
    public bool IsMigrantFamilyMember{get;set;}=false;
    public ApplicationUser? User{get;set;}
    public ICollection<Appointment>? Appointments{get;set;}
    public ICollection<Consultation>? Consultations{get;set;}
    public ICollection<MedicalRecord>? MedicalRecords{get;set;}
    public ICollection<Diagnosis>? Diagnoses{get;set;}
    public ICollection<Review>? Reviews{get;set;}
    public ICollection<FamilyMember>? FamilyMembers{get;set;}
}