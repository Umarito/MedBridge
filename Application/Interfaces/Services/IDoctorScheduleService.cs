public interface IDoctorScheduleService
{
    Task<List<GetDoctorScheduleDto>> GetByDoctorIdAsync(int doctorId);
    Task<Response<GetDoctorScheduleDto>> GetByDoctorAndDayAsync(int doctorId, DayOfWeek day);
    Task<Response<string>> UpsertAsync(DoctorSchedule schedule);
    Task<Response<string>> DeleteAsync(int id);
    Task<Response<string>> ActivateAsync(int id);
    Task<Response<string>> DeactivateAsync(int id);
    Task<List<GetDoctorScheduleDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
