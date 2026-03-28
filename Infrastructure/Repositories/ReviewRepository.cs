using Microsoft.EntityFrameworkCore;
using Dapper;

public class ReviewRepository(ApplicationDbContext applicationDBContext) : IReviewRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<Review?> GetByIdAsync(int id)
    {
        return await _context.Reviews.FindAsync(id);
    }

    public async Task<PagedResult<Review>> GetByDoctorAsync(int doctorId, int page, int size)
    {
        page = page <= 0 ? 1 : page;
        size = size <= 0 ? 10 : size;

        IQueryable<Review> query = _context.Reviews.AsNoTracking()
            .Where(x => x.DoctorId == doctorId && x.IsModerated);

        var totalCount = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(totalCount / (double)size);
        return new PagedResult<Review>
        {
            Items = items,
            Page = page,
            PageSize = size,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<IEnumerable<Review>> GetByPatientAsync(int patientId)
    {
        return await _context.Reviews.AsNoTracking().Where(x => x.PatientId == patientId).ToListAsync();
    }

    public async Task<bool> ExistsForConsultationAsync(int consultationId)
    {
        return await _context.Reviews.AsNoTracking().AnyAsync(x => x.ConsultationId == consultationId);
    }

    public async Task CreateAsync(Review review)
    {
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();
    }

    public async Task<decimal> GetAverageRatingAsync(int doctorId)
    {
        if (IsInMemory())
        {
            var avg = await _context.Reviews.AsNoTracking()
                .Where(x => x.DoctorId == doctorId && x.IsModerated)
                .Select(x => (decimal?)x.Rating)
                .AverageAsync();
            return avg ?? 0;
        }
        var sql = "select coalesce(avg(\"Rating\"),0) from \"Reviews\" where \"DoctorId\" = @doctorId and \"IsModerated\" = true";
        var conn = _context.Database.GetDbConnection();
        return await conn.ExecuteScalarAsync<decimal>(sql, new { doctorId });
    }

    public async Task<Dictionary<int,int>> GetRatingDistributionAsync(int doctorId)
    {
        if (IsInMemory())
        {
            var list = await _context.Reviews.AsNoTracking()
                .Where(x => x.DoctorId == doctorId && x.IsModerated)
                .ToListAsync();
            return list
                .GroupBy(x => x.Rating)
                .ToDictionary(g => g.Key, g => g.Count());
        }
        var sql = "select \"Rating\" as Rating, count(*) as Count from \"Reviews\" where \"DoctorId\" = @doctorId and \"IsModerated\" = true group by \"Rating\"";
        var conn = _context.Database.GetDbConnection();
        var rows = await conn.QueryAsync<(int Rating, int Count)>(sql, new { doctorId });
        return rows.ToDictionary(x => x.Rating, x => x.Count);
    }

    public async Task ModerateAsync(int id, bool isApproved)
    {
        if (isApproved)
        {
            if (IsInMemory())
            {
                var item = await _context.Reviews.FirstOrDefaultAsync(x => x.Id == id);
                if (item != null)
                {
                    item.IsModerated = true;
                    await _context.SaveChangesAsync();
                }
                return;
            }
            await _context.Reviews.Where(x => x.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsModerated, true));
        }
        else
        {
            var item = await _context.Reviews.FindAsync(id);
            if (item == null) return;
            _context.Reviews.Remove(item);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Reviews.FindAsync(id);
        if (entity != null)
        {
            _context.Reviews.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(Review review)
    {
        _context.Reviews.Update(review);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Review>> GetAllAsync()
    {
        return await _context.Reviews.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Reviews.AnyAsync(x => x.Id == id);
    }
}
