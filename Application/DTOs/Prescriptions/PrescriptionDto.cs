using System;
using System.Collections.Generic;

public class PrescriptionDto
{
    public int Id{get;set;}
    public int ConsultationId{get;set;}
    public int DoctorId{get;set;}
    public int PatientId{get;set;}
    public DateTime IssuedAt{get;set;}
    public DateTime ExpiresAt{get;set;}
    public PrescriptionStatus Status{get;set;}
    public string? Notes{get;set;}
    public string? QrCode{get;set;}
    public List<GetPrescriptionItemDto> Items{get;set;}=new();
}
