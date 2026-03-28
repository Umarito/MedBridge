

public class Payment : BaseEntity
{
    public string PayerId{get;set;}=null!;
    public decimal Amount{get;set;}
    public string Currency{get;set;}="TJS";
    public PaymentStatus Status{get;set;}=PaymentStatus.Pending;
    public PaymentMethod Method{get;set;}
    public PaymentReferenceType ReferenceType{get;set;}
    public int ReferenceId{get;set;}
    public string? ExternalTransactionId{get;set;}
    public DateTime? PaidAt{get;set;}
    public string? FailureReason{get;set;}
    public ApplicationUser? Payer{get;set;}
    public Appointment? Appointment{get;set;}
}