using System;
using System.Collections.Generic;

public class GetFamilyMemberWithAppointmentDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public string OwnerId{get;set;}
    public string FirstName{get;set;}
    public string LastName{get;set;}
    public DateTime? DateOfBirth{get;set;}
    public Gender Gender{get;set;}
    public FamilyRelationship Relationship{get;set;}
    public string? PhoneNumber{get;set;}
    public ICollection<GetAppointmentDto>? Appointments{get;set;}
}
