using System;
using System.Collections.Generic;

public class GetReviewWithConsultationDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public int DoctorId{get;set;}
    public int PatientId{get;set;}
    public int ConsultationId{get;set;}
    public int Rating{get;set;}
    public string? Comment{get;set;}
    public bool IsAnonymous{get;set;}
    public bool IsModerated{get;set;}
    public GetConsultationDto? Consultation{get;set;}
}
