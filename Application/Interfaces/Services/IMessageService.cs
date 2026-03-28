public interface IMessageService
{
    Task<PagedResult<GetMessageDto>> GetByConsultationIdAsync(int consultationId, int page, int size);
    Task<List<GetMessageDto>> GetLatestAsync(int consultationId, int count);
    Task<Response<string>> CreateAsync(InsertMessageDto dto);
    Task<Response<string>> MarkAsReadAsync(int consultationId, string readerId);
    Task<int> GetUnreadCountAsync(int consultationId, string userId);
    Task<Response<string>> DeleteAsync(int id);
    Task<Response<GetMessageDto>> GetByIdAsync(int id);
    Task<List<GetMessageDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
