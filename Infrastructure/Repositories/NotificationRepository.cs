using Microsoft.EntityFrameworkCore;

public class NotificationRepository(ApplicationDbContext applicationDBContext) : INotificationRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<PagedResult<Notification>> GetByUserAsync(string userId, int page, int size)
    {
        page = page <= 0 ? 1 : page;
        size = size <= 0 ? 10 : size;

        IQueryable<Notification> query = _context.Notifications.AsNoTracking().Where(x => x.UserId == userId);
        var totalCount = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(totalCount / (double)size);
        return new PagedResult<Notification>
        {
            Items = items,
            Page = page,
            PageSize = size,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<int> GetUnreadCountAsync(string userId)
    {
        return await _context.Notifications.AsNoTracking().CountAsync(x => x.UserId == userId && !x.IsRead);
    }

    public async Task CreateAsync(Notification notification)
    {
        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();
    }

    public async Task CreateRangeAsync(IEnumerable<Notification> items)
    {
        _context.Notifications.AddRange(items);
        await _context.SaveChangesAsync();
    }

    public async Task MarkAsReadAsync(int id)
    {
        if (IsInMemory())
        {
            var notification = await _context.Notifications.FirstOrDefaultAsync(x => x.Id == id);
            if (notification != null)
            {
                notification.IsRead = true;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Notifications.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsRead, true));
    }

    public async Task MarkAllAsReadAsync(string userId)
    {
        if (IsInMemory())
        {
            var items = await _context.Notifications.Where(x => x.UserId == userId && !x.IsRead).ToListAsync();
            if (items.Count > 0)
            {
                foreach (var n in items)
                    n.IsRead = true;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Notifications.Where(x => x.UserId == userId && !x.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsRead, true));
    }

    public async Task<Notification?> GetByIdAsync(int id)
    {
        return await _context.Notifications.FindAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Notifications.FindAsync(id);
        if (entity != null)
        {
            _context.Notifications.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(Notification notification)
    {
        _context.Notifications.Update(notification);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Notification>> GetAllAsync()
    {
        return await _context.Notifications.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Notifications.AnyAsync(x => x.Id == id);
    }
}
