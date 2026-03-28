using Microsoft.EntityFrameworkCore;

public class SpecializationRepository(ApplicationDbContext applicationDBContext) : ISpecializationRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;

    public async Task<List<Specialization>> GetAllActiveAsync()
    {
        return await _context.Specializations.AsNoTracking().Where(x => x.IsActive).ToListAsync();
    }

    public async Task<Specialization?> GetByIdAsync(int id)
    {
        return await _context.Specializations.FindAsync(id);
    }

    public async Task CreateAsync(Specialization spec)
    {
        _context.Specializations.Add(spec);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Specialization spec)
    {
        _context.Specializations.Update(spec);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var spec = await _context.Specializations.FindAsync(id);
        if (spec != null)
        {
            _context.Specializations.Remove(spec);
            await _context.SaveChangesAsync();
        }
    }

    public async Task ActivateAsync(int id)
    {
        var spec = await _context.Specializations.FindAsync(id);
        if (spec != null)
        {
            spec.IsActive = true;
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeactivateAsync(int id)
    {
        var spec = await _context.Specializations.FindAsync(id);
        if (spec != null)
        {
            spec.IsActive = false;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Specialization>> GetAllAsync()
    {
        return await _context.Specializations.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Specializations.AnyAsync(x => x.Id == id);
    }
}
