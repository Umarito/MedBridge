

public class PharmacyDrug : BaseEntity
{
    public int PharmacyId{get;set;}
    public int DrugId{get;set;}
    public decimal Price{get;set;}
    public bool IsAvailable{get;set;}=true;
    public int? StockQuantity{get;set;}
    public DateTime LastUpdatedAt{get;set;}
    public Pharmacy? Pharmacy{get;set;}
    public Drug? Drug{get;set;}
}