public class InsertReviewDto
{
    public int DoctorId{get;set;}
    public int PatientId{get;set;}
    public int ConsultationId{get;set;}
    public string? Comment{get;set;}
    public bool IsAnonymous{get;set;}
}