using Microsoft.EntityFrameworkCore;
using Dapper;

public class DrugRepository(ApplicationDbContext applicationDBContext) : IDrugRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<Drug?> GetByIdAsync(int id)
    {
        return await _context.Set<Drug>().FindAsync(id);
    }

    public async Task<IEnumerable<Drug>> SearchAsync(string query, DrugCategory? category)
    {
        if (IsInMemory())
        {
            IQueryable<Drug> q = _context.Set<Drug>().AsNoTracking()
                .Where(x => x.Name.Contains(query) || (x.GenericName != null && x.GenericName.Contains(query)));
            if (category != null)
                q = q.Where(x => x.Category == category);
            return await q.ToListAsync();
        }
        var sql = "select * from \"Drugs\" where (\"Name\" ILIKE @q or \"GenericName\" ILIKE @q)";
        if (category != null)
            sql += " and \"Category\" = @cat";
        var conn = _context.Database.GetDbConnection();
        return await conn.QueryAsync<Drug>(sql, new { q = $"%{query}%", cat = category });
    }

    public async Task<List<Drug>> GetByNameAsync(string name)
    {
        return await _context.Set<Drug>().AsNoTracking()
            .Where(x => x.Name == name || x.GenericName == name)
            .ToListAsync();
    }

    public async Task CreateAsync(Drug drug)
    {
        _context.Set<Drug>().Add(drug);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Drug drug)
    {
        _context.Set<Drug>().Update(drug);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var drug = await _context.Set<Drug>().FindAsync(id);
        if (drug != null)
        {
            _context.Set<Drug>().Remove(drug);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Drug>> GetAllAsync()
    {
        return await _context.Set<Drug>().AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Set<Drug>().AnyAsync(x => x.Id == id);
    }
}
