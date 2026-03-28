using System;

public class UpdatePharmacyDrugDto
{
    public int Id{get;set;}
    public int PharmacyId{get;set;}
    public int DrugId{get;set;}
    public decimal Price{get;set;}
    public bool IsAvailable{get;set;}
    public int? StockQuantity{get;set;}
    public DateTime LastUpdatedAt{get;set;}
}