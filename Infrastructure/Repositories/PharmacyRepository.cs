using Microsoft.EntityFrameworkCore;
using Dapper;

public class PharmacyRepository(ApplicationDbContext applicationDBContext) : IPharmacyRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<Pharmacy?> GetByIdAsync(int id)
    {
        return await _context.Pharmacies.FindAsync(id);
    }

    public async Task<List<Pharmacy>> GetByCityAsync(string city)
    {
        return await _context.Pharmacies.AsNoTracking().Where(x => x.City == city && x.IsActive).ToListAsync();
    }


    public async Task<List<Pharmacy>> GetNearbyAsync(decimal lat, decimal lon, decimal radiusKm)
    {
        if (IsInMemory())
        {
            var items = await _context.Pharmacies.AsNoTracking()
                .Where(x => x.Latitude != null && x.Longitude != null)
                .ToListAsync();
            return items.Where(p =>
            {
                var dLat = (double)(p.Latitude!.Value - lat);
                var dLon = (double)(p.Longitude!.Value - lon);
                var dist = Math.Sqrt(dLat * dLat + dLon * dLon) * 111.0; // rough km
                return dist <= (double)radiusKm;
            }).ToList();
        }
        var sql = """
select * from "Pharmacies"
where "Latitude" is not null and "Longitude" is not null
and (6371 * acos(
    cos(radians(@lat)) * cos(radians("Latitude")) * cos(radians("Longitude") - radians(@lon))
  + sin(radians(@lat)) * sin(radians("Latitude"))
)) <= @radiusKm
""";
        var conn = _context.Database.GetDbConnection();
        var list = await conn.QueryAsync<Pharmacy>(sql, new { lat, lon, radiusKm });
        return list.ToList();
    }

    public async Task CreateAsync(Pharmacy pharmacy)
    {
        _context.Pharmacies.Add(pharmacy);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Pharmacy pharmacy)
    {
        _context.Pharmacies.Update(pharmacy);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var pharmacy = await _context.Pharmacies.FindAsync(id);
        if (pharmacy != null)
        {
            _context.Pharmacies.Remove(pharmacy);
            await _context.SaveChangesAsync();
        }
    }

    public async Task ActivateAsync(int id)
    {
        if (IsInMemory())
        {
            var pharmacy = await _context.Pharmacies.FirstOrDefaultAsync(x => x.Id == id);
            if (pharmacy != null)
            {
                pharmacy.IsActive = true;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Pharmacies.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsActive, true));
    }

    public async Task DeactivateAsync(int id)
    {
        if (IsInMemory())
        {
            var pharmacy = await _context.Pharmacies.FirstOrDefaultAsync(x => x.Id == id);
            if (pharmacy != null)
            {
                pharmacy.IsActive = false;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Pharmacies.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsActive, false));
    }

    public async Task<List<Pharmacy>> GetAllAsync()
    {
        return await _context.Pharmacies.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Pharmacies.AnyAsync(x => x.Id == id);
    }
}
