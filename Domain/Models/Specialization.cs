public class Specialization : BaseEntity
{
    public string NameRus{get;set;}=null!;
    public string? NameTj{get;set;}
    public string? NameUz{get;set;}
    public string? IconUrl{get;set;}
    public bool IsActive{get;set;}=true;
    public ICollection<Doctor>? Doctors{get;set;}
}