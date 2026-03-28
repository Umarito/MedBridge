using System;
using System.Collections.Generic;

public class GetPrescriptionItemWithPrescriptionDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public int PrescriptionId{get;set;}
    public string DrugName{get;set;}
    public int? DrugId{get;set;}
    public string Dosage{get;set;}
    public string Frequency{get;set;}
    public int DurationDays{get;set;}
    public string? Instructions{get;set;}
    public int Quantity{get;set;}
    public GetPrescriptionDto? Prescription{get;set;}
}
