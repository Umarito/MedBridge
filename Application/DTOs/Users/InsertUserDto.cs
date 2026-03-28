using System;

public class InsertUserDto
{
    public string FirstName{get;set;}
    public string LastName{get;set;}
    public string? MiddleName{get;set;}
    public DateTime? DateOfBirth{get;set;}
    public Gender Gender{get;set;}
    public string? AvatarUrl{get;set;}
    public UserRole Role{get;set;}
    public Language Language{get;set;}
}