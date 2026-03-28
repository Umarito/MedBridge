using Microsoft.EntityFrameworkCore;
using Dapper;

public class PharmacyDrugRepository(ApplicationDbContext applicationDBContext) : IPharmacyDrugRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<List<PharmacyDrugDto>> GetAvailableByDrugAsync(int drugId)
    {
        if (IsInMemory())
        {
            var query =
                from pd in _context.PharmacyDrugs.AsNoTracking()
                join p in _context.Pharmacies.AsNoTracking() on pd.PharmacyId equals p.Id
                join d in _context.Set<Drug>().AsNoTracking() on pd.DrugId equals d.Id
                where pd.DrugId == drugId && pd.IsAvailable
                select new PharmacyDrugDto
                {
                    PharmacyId = pd.PharmacyId,
                    DrugId = pd.DrugId,
                    PharmacyName = p.Name,
                    PharmacyAddress = p.Address,
                    PharmacyCity = p.City,
                    PharmacyPhoneNumber = p.PhoneNumber,
                    DrugName = d.Name,
                    Price = pd.Price,
                    IsAvailable = pd.IsAvailable,
                    StockQuantity = pd.StockQuantity,
                    LastUpdatedAt = pd.LastUpdatedAt
                };
            return await query.ToListAsync();
        }
        var sql = """
select pd."PharmacyId", pd."DrugId", p."Name" as "PharmacyName", p."Address" as "PharmacyAddress", p."City" as "PharmacyCity",
       p."PhoneNumber" as "PharmacyPhoneNumber", d."Name" as "DrugName", pd."Price", pd."IsAvailable", pd."StockQuantity", pd."LastUpdatedAt"
from "PharmacyDrugs" pd
join "Pharmacies" p on p."Id" = pd."PharmacyId"
join "Drugs" d on d."Id" = pd."DrugId"
where pd."DrugId" = @drugId and pd."IsAvailable" = true
""";
        var conn = _context.Database.GetDbConnection();
        var list = await conn.QueryAsync<PharmacyDrugDto>(sql, new { drugId });
        return list.ToList();
    }

    public async Task<List<PharmacyDrugDto>> GetAvailableInCityAsync(int drugId, string city)
    {
        if (IsInMemory())
        {
            var query =
                from pd in _context.PharmacyDrugs.AsNoTracking()
                join p in _context.Pharmacies.AsNoTracking() on pd.PharmacyId equals p.Id
                join d in _context.Set<Drug>().AsNoTracking() on pd.DrugId equals d.Id
                where pd.DrugId == drugId && pd.IsAvailable && p.City == city
                select new PharmacyDrugDto
                {
                    PharmacyId = pd.PharmacyId,
                    DrugId = pd.DrugId,
                    PharmacyName = p.Name,
                    PharmacyAddress = p.Address,
                    PharmacyCity = p.City,
                    PharmacyPhoneNumber = p.PhoneNumber,
                    DrugName = d.Name,
                    Price = pd.Price,
                    IsAvailable = pd.IsAvailable,
                    StockQuantity = pd.StockQuantity,
                    LastUpdatedAt = pd.LastUpdatedAt
                };
            return await query.ToListAsync();
        }
        var sql = """
select pd."PharmacyId", pd."DrugId", p."Name" as "PharmacyName", p."Address" as "PharmacyAddress", p."City" as "PharmacyCity",
       p."PhoneNumber" as "PharmacyPhoneNumber", d."Name" as "DrugName", pd."Price", pd."IsAvailable", pd."StockQuantity", pd."LastUpdatedAt"
from "PharmacyDrugs" pd
join "Pharmacies" p on p."Id" = pd."PharmacyId"
join "Drugs" d on d."Id" = pd."DrugId"
where pd."DrugId" = @drugId and pd."IsAvailable" = true and p."City" = @city
""";
        var conn = _context.Database.GetDbConnection();
        var list = await conn.QueryAsync<PharmacyDrugDto>(sql, new { drugId, city });
        return list.ToList();
    }

    public async Task<List<PharmacyDrug>> GetByPharmacyIdAsync(int pharmacyId)
    {
        return await _context.PharmacyDrugs.AsNoTracking().Where(x => x.PharmacyId == pharmacyId).ToListAsync();
    }

    public async Task UpdateAvailabilityAsync(int pharmacyId, int drugId, bool isAvailable, decimal price)
    {
        var existing = await _context.PharmacyDrugs.FirstOrDefaultAsync(x => x.PharmacyId == pharmacyId && x.DrugId == drugId);
        if (existing == null)
        {
            var item = new PharmacyDrug
            {
                PharmacyId = pharmacyId,
                DrugId = drugId,
                IsAvailable = isAvailable,
                Price = price,
                LastUpdatedAt = DateTime.UtcNow
            };
            _context.PharmacyDrugs.Add(item);
        }
        else
        {
            existing.IsAvailable = isAvailable;
            existing.Price = price;
            existing.LastUpdatedAt = DateTime.UtcNow;
            _context.PharmacyDrugs.Update(existing);
        }
        await _context.SaveChangesAsync();
    }

    public async Task<PharmacyDrug?> GetByIdAsync(int pharmacyId, int drugId)
    {
        return await _context.PharmacyDrugs.FirstOrDefaultAsync(x => x.PharmacyId == pharmacyId && x.DrugId == drugId);
    }

    public async Task DeleteAsync(int pharmacyId, int drugId)
    {
        var entity = await _context.PharmacyDrugs.FirstOrDefaultAsync(x => x.PharmacyId == pharmacyId && x.DrugId == drugId);
        if (entity != null)
        {
            _context.PharmacyDrugs.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(PharmacyDrug pharmacyDrug)
    {
        _context.PharmacyDrugs.Update(pharmacyDrug);
        await _context.SaveChangesAsync();
    }

    public async Task<List<PharmacyDrug>> GetAllAsync()
    {
        return await _context.PharmacyDrugs.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int pharmacyId, int drugId)
    {
        return await _context.PharmacyDrugs.AnyAsync(x => x.PharmacyId == pharmacyId && x.DrugId == drugId);
    }

      public async Task DeleteAsync(int id)
    {
        var pharmacyDrug = await _context.PharmacyDrugs.FindAsync(id);
        if (pharmacyDrug != null)
        {
            _context.PharmacyDrugs.Remove(pharmacyDrug);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<PharmacyDrug?> GetByIdAsync(int id)
    {
        return await _context.PharmacyDrugs.FindAsync(id);
    }

        public async Task ActivateAsync(int id)
    {
        if (IsInMemory())
        {
            var pharmacy = await _context.PharmacyDrugs.FirstOrDefaultAsync(x => x.Id == id);
            if (pharmacy != null)
            {
                pharmacy.IsAvailable = true;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.PharmacyDrugs.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsAvailable, true));
    }

    public async Task DeactivateAsync(int id)
    {
        if (IsInMemory())
        {
            var pharmacy = await _context.PharmacyDrugs.FirstOrDefaultAsync(x => x.Id == id);
            if (pharmacy != null)
            {
                pharmacy.IsAvailable = false;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.PharmacyDrugs.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsAvailable, false));
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.PharmacyDrugs.AnyAsync(x => x.Id == id);
    }
}
