using System;

public class InsertPharmacyDrugDto
{
    public int PharmacyId{get;set;}
    public int DrugId{get;set;}
    public decimal Price{get;set;}
    public bool IsAvailable{get;set;}
    public int? StockQuantity{get;set;}
}