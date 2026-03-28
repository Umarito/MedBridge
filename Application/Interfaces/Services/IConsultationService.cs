public interface IConsultationService
{
    Task<Response<GetConsultationDto>> GetByIdAsync(int id);
    Task<Response<GetConsultationDto>> GetByAppointmentIdAsync(int appointmentId);
    Task<Response<ConsultationWithMessagesDto>> GetWithMessagesAsync(int id);
    Task<PagedResult<ConsultationDto>> GetHistoryByPatientAsync(int patientId, int page, int size);
    Task<PagedResult<ConsultationDto>> GetHistoryByDoctorAsync(int doctorId, int page, int size);
    Task<Response<string>> CreateAsync(InsertConsultationDto dto);
    Task<Response<string>> StartAsync(int id);
    Task<Response<string>> EndAsync(int id);
    Task<Response<string>> UpdateNotesAsync(int id, string notes, string? diagnosis, string? recommendations);
    Task<Response<string>> DeleteAsync(int id);
    Task<Response<string>> UpdateAsync(UpdateConsultationDto dto);
    Task<List<GetConsultationDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
