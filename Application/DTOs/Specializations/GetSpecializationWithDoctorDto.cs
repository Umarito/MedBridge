using System;
using System.Collections.Generic;

public class GetSpecializationWithDoctorDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public string NameRus{get;set;}
    public string? NameTj{get;set;}
    public string? NameUz{get;set;}
    public string? IconUrl{get;set;}
    public bool IsActive{get;set;}
    public ICollection<GetDoctorDto>? Doctors{get;set;}
}
