using System;
using System.Collections.Generic;

public class ConsultationWithMessagesDto
{
    public int Id{get;set;}
    public int AppointmentId{get;set;}
    public int DoctorId{get;set;}
    public int PatientId{get;set;}
    public DateTime? StartedAt{get;set;}
    public DateTime? EndedAt{get;set;}
    public int? DurationMinutes{get;set;}
    public ConsultationStatus Status{get;set;}
    public string? DoctorNotes{get;set;}
    public string? Diagnosis{get;set;}
    public string? Recommendations{get;set;}
    public string? VideoRoomId{get;set;}

    public string? DoctorFirstName{get;set;}
    public string? DoctorLastName{get;set;}
    public string? DoctorMiddleName{get;set;}
    public string? DoctorAvatarUrl{get;set;}

    public string? PatientFirstName{get;set;}
    public string? PatientLastName{get;set;}
    public string? PatientMiddleName{get;set;}
    public string? PatientAvatarUrl{get;set;}

    public List<GetMessageDto> Messages{get;set;}=new();
}
