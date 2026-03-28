public interface IPatientService
{
    Task<Response<GetPatientDto>> GetByIdAsync(int id);
    Task<Response<GetPatientDto>> GetByUserIdAsync(string userId);
    Task<Response<PatientWithUserDto>> GetWithUserAsync(int patientId);
    Task<Response<string>> CreateAsync(InsertPatientDto dto);
    Task<Response<string>> UpdateAsync(UpdatePatientDto dto);
    Task<Response<string>> DeleteAsync(int id);
    Task<List<GetPatientDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
