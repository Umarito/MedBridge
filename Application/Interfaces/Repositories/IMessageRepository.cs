public interface IMessageRepository
{
    Task<PagedResult<Message>> GetByConsultationIdAsync(int consultationId, int page, int size);
    Task<List<Message>> GetLatestAsync(int consultationId, int count);
    Task CreateAsync(Message message);
    Task MarkAsReadAsync(int consultationId, string readerId);
    Task<int> GetUnreadCountAsync(int consultationId, string userId);
    Task DeleteAsync(int id);
    Task UpdateAsync(Message message);
    Task<Message?> GetByIdAsync(int id);
    Task<List<Message>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
