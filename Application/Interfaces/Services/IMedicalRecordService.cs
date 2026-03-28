public interface IMedicalRecordService
{
    Task<Response<GetMedicalRecordDto>> GetByIdAsync(int id);
    Task<List<GetMedicalRecordDto>> GetByPatientAsync(int patientId, MedicalRecordType? type);
    Task<List<GetMedicalRecordDto>> GetSharedWithDoctorAsync(int patientId);
    Task<List<GetMedicalRecordDto>> GetByConsultationAsync(int consultationId);
    Task<Response<string>> CreateAsync(InsertMedicalRecordDto dto);
    Task<Response<string>> UpdateShareStatusAsync(int id, bool isShared);
    Task<Response<string>> DeleteAsync(int id);
    Task<long> GetTotalSizeByPatientAsync(int patientId);
    Task<Response<string>> UpdateAsync(UpdateMedicalRecordDto dto);
    Task<List<GetMedicalRecordDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
