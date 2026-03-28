using System;
using System.Collections.Generic;

public class GetPrescriptionWithPrescriptionItemDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public int ConsultationId{get;set;}
    public int DoctorId{get;set;}
    public int PatientId{get;set;}
    public DateTime IssuedAt{get;set;}
    public DateTime ExpiresAt{get;set;}
    public PrescriptionStatus Status{get;set;}
    public string? Notes{get;set;}
    public string? QrCode{get;set;}
    public ICollection<GetPrescriptionItemDto>? PrescriptionItems{get;set;}
}
