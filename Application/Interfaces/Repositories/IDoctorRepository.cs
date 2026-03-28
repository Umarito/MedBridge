public interface IDoctorRepository
{
    Task<Doctor?> GetByIdAsync(int id);
    Task<DoctorDetailsDto?> GetWithDetailsAsync(int id);
    Task<PagedResult<DoctorDto>> GetPagedAsync(DoctorFilter filter, PagedQuery pagedQuery);
    Task<List<Doctor>> GetByClinicIdAsync(int clinicId);
    Task<List<Doctor>> GetBySpecializationAsync(int specializationId);
    Task CreateAsync(Doctor doctor);
    Task UpdateAsync(Doctor doctor);
    Task VerifyAsync(int doctorId);
    Task UpdateRatingAsync(int id, decimal rating, int total);
    Task DeleteAsync(int id);
    Task<List<Doctor>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
