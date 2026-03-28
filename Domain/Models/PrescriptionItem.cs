
public class PrescriptionItem : BaseEntity
{
    public int PrescriptionId{get;set;}
    public string DrugName{get;set;}=null!;
    public int? DrugId{get;set;}
    public string Dosage{get;set;}=null!;
    public string Frequency{get;set;}=null!;
    public int DurationDays{get;set;}
    public string? Instructions{get;set;}
    public int Quantity{get;set;}=1;
    public Prescription? Prescription{get;set;}
    public Drug? Drug{get;set;}
}