public interface INotificationRepository
{
    Task<PagedResult<Notification>> GetByUserAsync(string userId, int page, int size);
    Task<int> GetUnreadCountAsync(string userId);
    Task CreateAsync(Notification notification);
    Task CreateRangeAsync(IEnumerable<Notification> items);
    Task MarkAsReadAsync(int id);
    Task MarkAllAsReadAsync(string userId);
    Task DeleteAsync(int id);
    Task UpdateAsync(Notification notification);
    Task<Notification?> GetByIdAsync(int id);
    Task<List<Notification>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
