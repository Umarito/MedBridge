using System;
using System.Collections.Generic;

public class GetDoctorScheduleWithDoctorDto
{
    public int Id{get;set;}
    public DateTime CreatedAt{get;set;}
    public DateTime? UpdatedAt{get;set;}
    public int DoctorId{get;set;}
    public DayOfWeek DayOfWeek{get;set;}
    public TimeSpan StartTime{get;set;}
    public TimeSpan EndTime{get;set;}
    public int SlotDurationMinutes{get;set;}
    public bool IsActive{get;set;}
    public GetDoctorDto? Doctor{get;set;}
}
