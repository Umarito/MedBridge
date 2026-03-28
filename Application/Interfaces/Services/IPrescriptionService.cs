public interface IPrescriptionService
{
    Task<Response<GetPrescriptionDto>> GetByIdAsync(int id);
    Task<Response<PrescriptionDto>> GetWithItemsAsync(int id);
    Task<List<GetPrescriptionDto>> GetByPatientAsync(int patientId);
    Task<List<GetPrescriptionDto>> GetActiveByPatientAsync(int patientId);
    Task<Response<GetPrescriptionDto>> GetByConsultationAsync(int consultationId);
    Task<Response<string>> CreateWithItemsAsync(Prescription prescription, List<PrescriptionItem> items);
    Task<Response<string>> UpdateStatusAsync(int id, PrescriptionStatus status);
    Task<Response<string>> DeleteAsync(int id);
    Task<Response<string>> UpdateAsync(UpdatePrescriptionDto dto);
    Task<List<GetPrescriptionDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
