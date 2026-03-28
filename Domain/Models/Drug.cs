

public class Drug : BaseEntity
{
    public string Name{get;set;}=null!;
    public string? GenericName{get;set;}
    public string? Manufacturer{get;set;}
    public DrugCategory Category{get;set;}
    public DrugForm Form{get;set;}
    public string? Dosage{get;set;}
    public bool RequiresPrescription{get;set;}=false;
    public string? ImageUrl{get;set;}
    public ICollection<PrescriptionItem>? PrescriptionItems{get;set;}
    public ICollection<PharmacyDrug>? PharmacyDrugs{get;set;}
}