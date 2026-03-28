public interface IAppointmentRepository
{
    Task<Appointment?> GetByIdAsync(int id);
    Task<AppointmentDetailsDto?> GetWithDetailsAsync(int id);
    Task<PagedResult<Appointment>> GetByPatientAsync(int patientId, AppointmentStatus? status, int page, int size);
    Task<List<Appointment>> GetByDoctorAsync(int doctorId, DateTime date);
    Task<List<Appointment>> GetUpcomingByPatientAsync(int patientId);
    Task CreateAsync(Appointment appointment);
    Task UpdateStatusAsync(int id, AppointmentStatus status);
    Task CancelAsync(int id, string reason);
    Task<bool> HasConflictAsync(int doctorId, DateTime scheduledAt);
    Task DeleteAsync(int id);
    Task UpdateAsync(Appointment appointment);
    Task<List<Appointment>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
