public interface IDiagnosisService
{
    Task<List<GetDiagnosisDto>> GetByPatientAsync(int patientId);
    Task<List<GetDiagnosisDto>> GetActiveByPatientAsync(int patientId);
    Task<Response<string>> CreateAsync(InsertDiagnosisDto dto);
    Task<Response<string>> UpdateStatusAsync(int id, DiagnosisStatus status);
    Task<Response<string>> DeleteAsync(int id);
    Task<Response<GetDiagnosisDto>> GetByIdAsync(int id);
    Task<List<GetDiagnosisDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
