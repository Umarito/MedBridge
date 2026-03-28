using System;
using System.Collections.Generic;

public class GetNotificationWithUserDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public string UserId{get;set;}
    public string Title{get;set;}
    public string Body{get;set;}
    public NotificationType Type{get;set;}
    public bool IsRead{get;set;}
    public string? Data{get;set;}
    public int? ReferenceId{get;set;}
    public GetUserDto? User{get;set;}
}
