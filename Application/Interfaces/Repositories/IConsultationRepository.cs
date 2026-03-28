public interface IConsultationRepository
{
    Task<Consultation?> GetByIdAsync(int id);
    Task<Consultation?> GetByAppointmentIdAsync(int appointmentId);
    Task<ConsultationWithMessagesDto?> GetWithMessagesAsync(int id);
    Task<PagedResult<ConsultationDto>> GetHistoryByPatientAsync(int patientId, int page, int size);
    Task<PagedResult<ConsultationDto>> GetHistoryByDoctorAsync(int doctorId, int page, int size);
    Task CreateAsync(Consultation consultation);
    Task StartAsync(int id);
    Task EndAsync(int id);
    Task UpdateNotesAsync(int id, string notes, string? diagnosis, string? recommendations);
    Task DeleteAsync(int id);
    Task UpdateAsync(Consultation consultation);
    Task<List<Consultation>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
