using System;

public class PharmacyDrugDto
{
    public int PharmacyId{get;set;}
    public int DrugId{get;set;}
    public string? PharmacyName{get;set;}
    public string? PharmacyAddress{get;set;}
    public string? PharmacyCity{get;set;}
    public string? PharmacyPhoneNumber{get;set;}
    public string? DrugName{get;set;}
    public decimal Price{get;set;}
    public bool IsAvailable{get;set;}
    public int? StockQuantity{get;set;}
    public DateTime LastUpdatedAt{get;set;}
}
