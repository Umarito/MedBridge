using System;
using System.Collections.Generic;

public class GetMessageWithConsultationDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public int ConsultationId{get;set;}
    public string SenderId{get;set;}
    public UserRole SenderRole{get;set;}
    public string Content{get;set;}
    public MessageType Type{get;set;}
    public string? AttachmentUrl{get;set;}
    public DateTime SentAt{get;set;}
    public bool IsRead{get;set;}
    public GetConsultationDto? Consultation{get;set;}
}
