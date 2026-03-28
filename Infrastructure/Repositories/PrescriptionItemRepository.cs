using Microsoft.EntityFrameworkCore;

public class PrescriptionItemRepository(ApplicationDbContext applicationDBContext) : IPrescriptionItemRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;

    public async Task<List<PrescriptionItem>> GetByPrescriptionIdAsync(int prescriptionId)
    {
        return await _context.PrescriptionItems.AsNoTracking().Where(x => x.PrescriptionId == prescriptionId).ToListAsync();
    }

    public async Task CreateRangeAsync(IEnumerable<PrescriptionItem> items)
    {
        _context.PrescriptionItems.AddRange(items);
        await _context.SaveChangesAsync();
    }

    public async Task<PrescriptionItem?> GetByIdAsync(int id)
    {
        return await _context.PrescriptionItems.FindAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.PrescriptionItems.FindAsync(id);
        if (entity != null)
        {
            _context.PrescriptionItems.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(PrescriptionItem item)
    {
        _context.PrescriptionItems.Update(item);
        await _context.SaveChangesAsync();
    }

    public async Task<List<PrescriptionItem>> GetAllAsync()
    {
        return await _context.PrescriptionItems.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.PrescriptionItems.AnyAsync(x => x.Id == id);
    }
}
