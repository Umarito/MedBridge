public interface IMedicalRecordRepository
{
    Task<MedicalRecord?> GetByIdAsync(int id);
    Task<IEnumerable<MedicalRecord>> GetByPatientAsync(int patientId, MedicalRecordType? type);
    Task<IEnumerable<MedicalRecord>> GetSharedWithDoctorAsync(int patientId);
    Task<IEnumerable<MedicalRecord>> GetByConsultationAsync(int consultationId);
    Task<MedicalRecord> CreateAsync(MedicalRecord record);
    Task UpdateShareStatusAsync(int id, bool isShared);
    Task DeleteAsync(int id);
    Task UpdateAsync( MedicalRecord medicalRecord);
    Task<List<MedicalRecord>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
    Task<long> GetTotalSizeByPatientAsync(int patientId);
}
