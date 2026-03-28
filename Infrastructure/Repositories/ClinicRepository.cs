using Microsoft.EntityFrameworkCore;
using Dapper;
using System.Text;

public class ClinicRepository(ApplicationDbContext applicationDBContext) : IClinicRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<Clinic?> GetByIdAsync(int id)
    {
        return await _context.Clinics.FindAsync(id);
    }

    public async Task<PagedResult<Clinic>> GetPagedAsync(ClinicFilter filter, PagedQuery pagedQuery)
    {
        if (IsInMemory())
        {
            var pageInMemory = pagedQuery.Page <= 0 ? 1 : pagedQuery.Page;
            var pageSizeInMemory = pagedQuery.PageSize <= 0 ? 10 : pagedQuery.PageSize;

            IQueryable<Clinic> query = _context.Clinics.AsNoTracking();
            if (filter != null)
            {
                if (!string.IsNullOrWhiteSpace(filter.City))
                    query = query.Where(x => x.City.Contains(filter.City));
                if (filter.IsActive != null)
                    query = query.Where(x => x.IsActive == filter.IsActive);
                if (filter.IsVerified != null)
                    query = query.Where(x => x.IsVerified == filter.IsVerified);
            }

            var totalCountInMemory = await query.CountAsync();
            var itemsInMemory = await query.OrderByDescending(x => x.Id)
                .Skip((pageInMemory - 1) * pageSizeInMemory)
                .Take(pageSizeInMemory)
                .ToListAsync();

            var totalPagesInMemory = (int)Math.Ceiling(totalCountInMemory / (double)pageSizeInMemory);
            return new PagedResult<Clinic>
            {
                Items = itemsInMemory,
                Page = pageInMemory,
                PageSize = pageSizeInMemory,
                TotalCount = totalCountInMemory,
                TotalPages = totalPagesInMemory
            };
        }
        var page = pagedQuery.Page <= 0 ? 1 : pagedQuery.Page;
        var pageSize = pagedQuery.PageSize <= 0 ? 10 : pagedQuery.PageSize;

        var sb = new StringBuilder();
        sb.Append("select * from \"Clinics\" where 1=1");
        var parameters = new DynamicParameters();

        if (filter != null)
        {
            if (!string.IsNullOrWhiteSpace(filter.City))
            {
                sb.Append(" and \"City\" LIKE @City");
                parameters.Add("City", $"%{filter.City}%");
            }
            if (filter.IsActive != null)
            {
                sb.Append(" and \"IsActive\" = @IsActive");
                parameters.Add("IsActive", filter.IsActive);
            }
            if (filter.IsVerified != null)
            {
                sb.Append(" and \"IsVerified\" = @IsVerified");
                parameters.Add("IsVerified", filter.IsVerified);
            }
        }

        var countSql = "select count(*) from (" + sb.ToString() + ") q";
        var conn = _context.Database.GetDbConnection();
        var totalCount = await conn.ExecuteScalarAsync<int>(countSql, parameters);

        sb.Append(" order by \"Id\" desc limit @Take offset @Skip");
        parameters.Add("Take", pageSize);
        parameters.Add("Skip", (page - 1) * pageSize);

        var items = (await conn.QueryAsync<Clinic>(sb.ToString(), parameters)).ToList();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResult<Clinic>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<List<Clinic>> GetByCityAsync(string city)
    {
        return await _context.Clinics.AsNoTracking().Where(x => x.City == city && x.IsActive).ToListAsync();
    }

    public async Task CreateAsync(Clinic clinic)
    {
        _context.Clinics.Add(clinic);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Clinic clinic)
    {
        _context.Clinics.Update(clinic);
        await _context.SaveChangesAsync();
    }

    public async Task VerifyAsync(int id)
    {
        if (IsInMemory())
        {
            var clinic = await _context.Clinics.FirstOrDefaultAsync(x => x.Id == id);
            if (clinic != null)
            {
                clinic.IsVerified = true;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Clinics.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsVerified, true));
    }

    public async Task DeactivateAsync(int id)
    {
        if (IsInMemory())
        {
            var clinic = await _context.Clinics.FirstOrDefaultAsync(x => x.Id == id);
            if (clinic != null)
            {
                clinic.IsActive = false;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Clinics.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsActive, false));
    }

    public async Task ActivateAsync(int id)
    {
        if (IsInMemory())
        {
            var clinic = await _context.Clinics.FirstOrDefaultAsync(x => x.Id == id);
            if (clinic != null)
            {
                clinic.IsActive = true;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Clinics.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsActive, true));
    }

    public async Task DeleteAsync(int id)
    {
        var clinic = await _context.Clinics.FindAsync(id);
        if (clinic != null)
        {
            _context.Clinics.Remove(clinic);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Clinic>> GetAllAsync()
    {
        return await _context.Clinics.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Clinics.AnyAsync(x => x.Id == id);
    }
}
