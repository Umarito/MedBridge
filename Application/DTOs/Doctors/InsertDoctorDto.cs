public class InsertDoctorDto
{
    public string UserId{get;set;}
    public int SpecializationId{get;set;}
    public int? ClinicId{get;set;}
    public string LicenseNumber{get;set;}
    public int ExperienceYears{get;set;}
    public string Education{get;set;}
    public string? About{get;set;}
    public decimal ConsultationPrice{get;set;}
    public bool IsAvailableOnline{get;set;}
}