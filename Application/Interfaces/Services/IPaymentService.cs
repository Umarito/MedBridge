public interface IPaymentService
{
    Task<Response<GetPaymentDto>> GetByIdAsync(int id);
    Task<Response<GetPaymentDto>> GetByReferenceAsync(int referenceId, PaymentReferenceType type);
    Task<PagedResult<GetPaymentDto>> GetByPayerAsync(string payerId, int page, int size);
    Task<Response<string>> CreateAsync(InsertPaymentDto dto);
    Task<Response<string>> UpdateStatusAsync(int id, PaymentStatus status, string? externalId);
    Task<decimal> GetTotalSpentAsync(int patientId);
    Task<decimal> GetRevenueByDoctorAsync(int doctorId, DateTime from, DateTime to);
    Task<Response<string>> DeleteAsync(int id);
    Task<Response<string>> UpdateAsync(UpdatePaymentDto dto);
    Task<List<GetPaymentDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
