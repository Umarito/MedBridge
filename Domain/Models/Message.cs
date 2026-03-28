

public class Message : BaseEntity
{
    public int ConsultationId{get;set;}
    public string SenderId{get;set;}=null!;
    public UserRole SenderRole{get;set;}
    public string Content{get;set;}=null!;
    public MessageType Type{get;set;}=MessageType.Text;
    public string? AttachmentUrl{get;set;}
    public DateTime SentAt{get;set;}
    public bool IsRead{get;set;}=false;
    public Consultation? Consultation{get;set;}
    public ApplicationUser? Sender{get;set;}
}