public interface IDoctorService
{
    Task<Response<GetDoctorDto>> GetByIdAsync(int id);
    Task<Response<DoctorDetailsDto>> GetWithDetailsAsync(int id);
    Task<PagedResult<DoctorDto>> GetPagedAsync(DoctorFilter filter, PagedQuery pagedQuery);
    Task<List<GetDoctorDto>> GetByClinicIdAsync(int clinicId);
    Task<List<GetDoctorDto>> GetBySpecializationAsync(int specializationId);
    Task<Response<string>> CreateAsync(InsertDoctorDto dto);
    Task<Response<string>> UpdateAsync(UpdateDoctorDto dto);
    Task<Response<string>> VerifyAsync(int doctorId);
    Task<Response<string>> UpdateRatingAsync(int id, decimal rating, int total);
    Task<Response<string>> DeleteAsync(int id);
    Task<List<GetDoctorDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
