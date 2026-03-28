

public class Notification : BaseEntity
{
    public string UserId{get;set;}=null!;
    public string Title{get;set;}=null!;
    public string Body{get;set;}=null!;
    public NotificationType Type{get;set;}
    public bool IsRead{get;set;}=false;
    public string? Data{get;set;}
    public int? ReferenceId{get;set;}
    public ApplicationUser? User{get;set;}
}