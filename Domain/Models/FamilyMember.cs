
public class FamilyMember : BaseEntity
{
    public string OwnerId{get;set;}=null!;
    public string FirstName{get;set;}=null!;
    public string LastName{get;set;}=null!;
    public DateTime? DateOfBirth{get;set;}
    public Gender Gender{get;set;}
    public FamilyRelationship Relationship{get;set;}
    public string? PhoneNumber{get;set;}
    public ApplicationUser? Owner{get;set;}
    public ICollection<Appointment>? Appointments{get;set;}
}