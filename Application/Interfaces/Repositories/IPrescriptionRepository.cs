public interface IPrescriptionRepository
{
    Task<Prescription?> GetByIdAsync(int id);
    Task<PrescriptionDto?> GetWithItemsAsync(int id);
    Task<List<Prescription>> GetByPatientAsync(int patientId);
    Task<List<Prescription>> GetActiveByPatientAsync(int patientId);
    Task<Prescription?> GetByConsultationAsync(int consultationId);
    Task CreateWithItemsAsync(Prescription prescription, List<PrescriptionItem> items);
    Task UpdateStatusAsync(int id, PrescriptionStatus status);
    Task AddAsync(Prescription prescription);
    Task DeleteAsync(int id);
    Task UpdateAsync(Prescription prescription);
    Task<List<Prescription>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
