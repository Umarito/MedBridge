using System;
using System.Collections.Generic;

public class GetPaymentWithAppointmentDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public string PayerId{get;set;}
    public decimal Amount{get;set;}
    public string Currency{get;set;}
    public PaymentStatus Status{get;set;}
    public PaymentMethod Method{get;set;}
    public PaymentReferenceType ReferenceType{get;set;}
    public int ReferenceId{get;set;}
    public string? ExternalTransactionId{get;set;}
    public DateTime? PaidAt{get;set;}
    public string? FailureReason{get;set;}
    public GetAppointmentDto? Appointment{get;set;}
}
