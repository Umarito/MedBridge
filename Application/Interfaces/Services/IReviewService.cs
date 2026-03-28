public interface IReviewService
{
    Task<Response<GetReviewDto>> GetByIdAsync(int id);
    Task<PagedResult<GetReviewDto>> GetByDoctorAsync(int doctorId, int page, int size);
    Task<IEnumerable<GetReviewDto>> GetByPatientAsync(int patientId);
    Task<bool> ExistsForConsultationAsync(int consultationId);
    Task<Response<string>> CreateAsync(InsertReviewDto dto);
    Task<decimal> GetAverageRatingAsync(int doctorId);
    Task<Dictionary<int,int>> GetRatingDistributionAsync(int doctorId);
    Task<Response<string>> ModerateAsync(int id, bool isApproved);
}
