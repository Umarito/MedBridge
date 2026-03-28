using System;

public class InsertFamilyMemberDto
{
    public string OwnerId{get;set;}
    public string FirstName{get;set;}
    public string LastName{get;set;}
    public DateTime? DateOfBirth{get;set;}
    public Gender Gender{get;set;}
    public FamilyRelationship Relationship{get;set;}
    public string? PhoneNumber{get;set;}
}