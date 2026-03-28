public class UpdatePatientDto
{
    public int Id{get;set;}
    public string UserId{get;set;}
    public BloodType? BloodType{get;set;}
    public decimal? Height{get;set;}
    public decimal? Weight{get;set;}
    public string? Allergies{get;set;}
    public string? ChronicDiseases{get;set;}
    public string? EmergencyContactName{get;set;}
    public string? EmergencyContactPhone{get;set;}
    public bool IsMigrantFamilyMember{get;set;}
}