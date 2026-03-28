public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(int id);
    Task<Payment?> GetByReferenceAsync(int referenceId, PaymentReferenceType type);
    Task<PagedResult<Payment>> GetByPayerAsync(string payerId, int page, int size);
    Task<Payment> CreateAsync(Payment payment);
    Task UpdateStatusAsync(int id, PaymentStatus status, string? externalId);
    Task<decimal> GetTotalSpentAsync(int patientId);
    Task<decimal> GetRevenueByDoctorAsync(int doctorId, DateTime from, DateTime to);
    Task DeleteAsync(int id);
    Task UpdateAsync(Payment payment);
    Task<List<Payment>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
