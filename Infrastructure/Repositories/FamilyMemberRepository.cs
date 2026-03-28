using Microsoft.EntityFrameworkCore;

public class FamilyMemberRepository(ApplicationDbContext applicationDBContext) : IFamilyMemberRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;

    public async Task<List<FamilyMember>> GetByOwnerIdAsync(string ownerId)
    {
        return await _context.FamilyMembers.AsNoTracking().Where(x => x.OwnerId == ownerId).ToListAsync();
    }

    public async Task<FamilyMember?> GetByIdAsync(int id)
    {
        return await _context.FamilyMembers.FindAsync(id);
    }

    public async Task CreateAsync(FamilyMember member)
    {
        _context.FamilyMembers.Add(member);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(FamilyMember member)
    {
        _context.FamilyMembers.Update(member);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _context.FamilyMembers.FindAsync(id);
        if (item == null) return;
        _context.FamilyMembers.Remove(item);
        await _context.SaveChangesAsync();
    }

    public async Task<List<FamilyMember>> GetAllAsync()
    {
        return await _context.FamilyMembers.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.FamilyMembers.AnyAsync(x => x.Id == id);
    }
}
