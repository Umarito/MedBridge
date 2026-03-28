public interface IAppointmentService
{
    Task<Response<GetAppointmentDto>> GetByIdAsync(int id);
    Task<Response<AppointmentDetailsDto>> GetWithDetailsAsync(int id);
    Task<PagedResult<GetAppointmentDto>> GetByPatientAsync(int patientId, AppointmentStatus? status, int page, int size);
    Task<List<GetAppointmentDto>> GetByDoctorAsync(int doctorId, DateTime date);
    Task<List<GetAppointmentDto>> GetUpcomingByPatientAsync(int patientId);
    Task<Response<string>> CreateAsync(InsertAppointmentDto dto);
    Task<Response<string>> UpdateStatusAsync(int id, AppointmentStatus status);
    Task<Response<string>> CancelAsync(int id, string reason);
    Task<bool> HasConflictAsync(int doctorId, DateTime scheduledAt);
    Task<Response<string>> DeleteAsync(int id);
    Task<Response<string>> UpdateAsync(UpdateAppointmentDto dto);
    Task<List<GetAppointmentDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
