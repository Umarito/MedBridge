using System;
using System.Collections.Generic;

public class GetDrugWithPrescriptionItemDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public string Name{get;set;}
    public string? GenericName{get;set;}
    public string? Manufacturer{get;set;}
    public DrugCategory Category{get;set;}
    public DrugForm Form{get;set;}
    public string? Dosage{get;set;}
    public bool RequiresPrescription{get;set;}
    public string? ImageUrl{get;set;}
    public ICollection<GetPrescriptionItemDto>? PrescriptionItems{get;set;}
}
