public interface IDoctorScheduleRepository
{
    Task AddAsync(DoctorSchedule doctorSchedule);
    Task<List<DoctorSchedule>> GetByDoctorIdAsync(int doctorId);
    Task<DoctorSchedule?> GetByDoctorAndDayAsync(int doctorId, DayOfWeek day);
    Task UpsertAsync(DoctorSchedule schedule);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);
    Task<List<DoctorSchedule>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
