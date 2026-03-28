using System;
using System.Collections.Generic;

public class GetPharmacyDrugWithPharmacyDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public int PharmacyId{get;set;}
    public int DrugId{get;set;}
    public decimal Price{get;set;}
    public bool IsAvailable{get;set;}
    public int? StockQuantity{get;set;}
    public DateTime LastUpdatedAt{get;set;}
    public GetPharmacyDto? Pharmacy{get;set;}
}
