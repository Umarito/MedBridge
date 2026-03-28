using System;

public class InsertMessageDto
{
    public int ConsultationId{get;set;}
    public string SenderId{get;set;}
    public UserRole SenderRole{get;set;}
    public string Content{get;set;}
    public MessageType Type{get;set;}
    public string? AttachmentUrl{get;set;}
}