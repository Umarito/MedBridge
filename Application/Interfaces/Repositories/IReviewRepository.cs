public interface IReviewRepository
{
    Task<Review?> GetByIdAsync(int id);
    Task UpdateAsync(Review member);
    Task DeleteAsync(int id);
    Task<List<Review>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
    Task<PagedResult<Review>> GetByDoctorAsync(int doctorId, int page, int size);
    Task<IEnumerable<Review>> GetByPatientAsync(int patientId);
    Task<bool> ExistsForConsultationAsync(int consultationId);
    Task CreateAsync(Review review);
    Task<decimal> GetAverageRatingAsync(int doctorId);
    Task<Dictionary<int,int>> GetRatingDistributionAsync(int doctorId);
    Task ModerateAsync(int id, bool isApproved);
}
