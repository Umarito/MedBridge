using Microsoft.EntityFrameworkCore;

public class MessageRepository(ApplicationDbContext applicationDBContext) : IMessageRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<PagedResult<Message>> GetByConsultationIdAsync(int consultationId, int page, int size)
    {
        page = page <= 0 ? 1 : page;
        size = size <= 0 ? 10 : size;

        IQueryable<Message> query = _context.Messages.AsNoTracking().Where(x => x.ConsultationId == consultationId);
        var totalCount = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.SentAt)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)size);
        return new PagedResult<Message>
        {
            Items = items,
            Page = page,
            PageSize = size,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<List<Message>> GetLatestAsync(int consultationId, int count)
    {
        return await _context.Messages.AsNoTracking()
            .Where(x => x.ConsultationId == consultationId)
            .OrderByDescending(x => x.SentAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task CreateAsync(Message message)
    {
        _context.Messages.Add(message);
        await _context.SaveChangesAsync();
    }

    public async Task MarkAsReadAsync(int consultationId, string readerId)
    {
        if (IsInMemory())
        {
            var messages = await _context.Messages
                .Where(x => x.ConsultationId == consultationId && x.SenderId != readerId && !x.IsRead)
                .ToListAsync();
            if (messages.Count > 0)
            {
                foreach (var m in messages)
                    m.IsRead = true;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Messages.Where(x => x.ConsultationId == consultationId && x.SenderId != readerId && !x.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsRead, true));
    }

    public async Task<int> GetUnreadCountAsync(int consultationId, string userId)
    {
        return await _context.Messages.AsNoTracking()
            .CountAsync(x => x.ConsultationId == consultationId && x.SenderId != userId && !x.IsRead);
    }

    public async Task<Message?> GetByIdAsync(int id)
    {
        return await _context.Messages.FindAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Messages.FindAsync(id);
        if (entity != null)
        {
            _context.Messages.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(Message message)
    {
        _context.Messages.Update(message);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Message>> GetAllAsync()
    {
        return await _context.Messages.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Messages.AnyAsync(x => x.Id == id);
    }
}
