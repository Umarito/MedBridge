public interface IDiagnosisRepository
{
    Task<List<Diagnosis>> GetByPatientAsync(int patientId);
    Task<List<Diagnosis>> GetActiveByPatientAsync(int patientId);
    Task CreateAsync(Diagnosis diagnosis);
    Task UpdateStatusAsync(int id, DiagnosisStatus status);
    Task DeleteAsync(int id);
    Task<Diagnosis?> GetByIdAsync(int id);
    Task<List<Diagnosis>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
