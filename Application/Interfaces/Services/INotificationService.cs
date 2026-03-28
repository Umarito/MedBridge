public interface INotificationService
{
    Task<PagedResult<GetNotificationDto>> GetByUserAsync(string userId, int page, int size);
    Task<int> GetUnreadCountAsync(string userId);
    Task<Response<string>> CreateAsync(InsertNotificationDto dto);
    Task<Response<string>> CreateRangeAsync(IEnumerable<Notification> items);
    Task<Response<string>> MarkAsReadAsync(int id);
    Task<Response<string>> MarkAllAsReadAsync(string userId);
}
