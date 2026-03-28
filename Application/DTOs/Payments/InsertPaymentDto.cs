using System;

public class InsertPaymentDto
{
    public string PayerId{get;set;}
    public decimal Amount{get;set;}
    public string Currency{get;set;}
    public PaymentMethod Method{get;set;}
    public PaymentReferenceType ReferenceType{get;set;}
    public int ReferenceId{get;set;}
}