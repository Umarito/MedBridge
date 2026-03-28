public interface IPatientRepository
{
    Task<Patient?> GetByIdAsync(int id);
    Task<Patient?> GetByUserIdAsync(string userId);
    Task<PatientWithUserDto?> GetWithUserAsync(int patientId);
    Task CreateAsync(Patient patient);
    Task UpdateAsync(Patient patient);
    Task DeleteAsync(int id);
    Task<List<Patient>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
