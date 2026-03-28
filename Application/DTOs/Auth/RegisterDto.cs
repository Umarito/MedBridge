using System;

public class RegisterDto
{
    public string Email {get; set;} = string.Empty; 
    public string Password {get;set;} = null!; 
    public string FirstName {get; set;} = string.Empty;
    public string? LastName {get; set;}
    public string? MiddleName {get; set;}
}