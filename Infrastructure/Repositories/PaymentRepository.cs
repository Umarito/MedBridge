using Microsoft.EntityFrameworkCore;
using Dapper;

public class PaymentRepository(ApplicationDbContext applicationDBContext) : IPaymentRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<Payment?> GetByIdAsync(int id)
    {
        return await _context.Payments.FindAsync(id);
    }

    public async Task<Payment?> GetByReferenceAsync(int referenceId, PaymentReferenceType type)
    {
        return await _context.Payments.AsNoTracking().FirstOrDefaultAsync(x => x.ReferenceId == referenceId && x.ReferenceType == type);
    }

    public async Task<PagedResult<Payment>> GetByPayerAsync(string payerId, int page, int size)
    {
        page = page <= 0 ? 1 : page;
        size = size <= 0 ? 10 : size;

        IQueryable<Payment> query = _context.Payments.AsNoTracking().Where(x => x.PayerId == payerId);
        var totalCount = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(totalCount / (double)size);
        return new PagedResult<Payment>
        {
            Items = items,
            Page = page,
            PageSize = size,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<Payment> CreateAsync(Payment payment)
    {
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();
        return payment;
    }

    public async Task UpdateStatusAsync(int id, PaymentStatus status, string? externalId)
    {
        var now = DateTime.UtcNow;
        if (IsInMemory())
        {
            var payment = await _context.Payments.FirstOrDefaultAsync(x => x.Id == id);
            if (payment != null)
            {
                payment.Status = status;
                payment.ExternalTransactionId = externalId;
                if (status == PaymentStatus.Completed)
                    payment.PaidAt = now;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Payments.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Status, status)
                .SetProperty(x => x.ExternalTransactionId, externalId)
                .SetProperty(x => x.PaidAt, x => status == PaymentStatus.Completed ? now : x.PaidAt));
    }

    public async Task<decimal> GetTotalSpentAsync(int patientId)
    {
        if (IsInMemory())
        {
            return await _context.Payments.AsNoTracking()
                .Where(x => x.ReferenceType == PaymentReferenceType.Appointment && x.ReferenceId == patientId && x.Status == PaymentStatus.Completed)
                .SumAsync(x => x.Amount);
        }
        var sql = "select coalesce(sum(\"Amount\"),0) from \"Payments\" where \"ReferenceType\" = @rt and \"ReferenceId\" = @patientId and \"Status\" = @st";
        var conn = _context.Database.GetDbConnection();
        return await conn.ExecuteScalarAsync<decimal>(sql, new { rt = PaymentReferenceType.Appointment, patientId, st = PaymentStatus.Completed });
    }

    public async Task<decimal> GetRevenueByDoctorAsync(int doctorId, DateTime from, DateTime to)
    {
        if (IsInMemory())
        {
            var appointmentIds = await _context.Appointments.AsNoTracking()
                .Where(x => x.DoctorId == doctorId)
                .Select(x => x.Id)
                .ToListAsync();
            return await _context.Payments.AsNoTracking()
                .Where(x => x.ReferenceType == PaymentReferenceType.Appointment &&
                            appointmentIds.Contains(x.ReferenceId) &&
                            x.Status == PaymentStatus.Completed &&
                            x.CreatedAt >= from && x.CreatedAt <= to)
                .SumAsync(x => x.Amount);
        }
        var sql = "select coalesce(sum(p.\"Amount\"),0) from \"Payments\" p join \"Appointments\" a on a.\"Id\" = p.\"ReferenceId\" where p.\"ReferenceType\" = @rt and a.\"DoctorId\" = @doctorId and p.\"Status\" = @st and p.\"CreatedAt\" >= @from and p.\"CreatedAt\" <= @to";
        var conn = _context.Database.GetDbConnection();
        return await conn.ExecuteScalarAsync<decimal>(sql, new { rt = PaymentReferenceType.Appointment, doctorId, st = PaymentStatus.Completed, from, to });
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Payments.FindAsync(id);
        if (entity != null)
        {
            _context.Payments.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(Payment payment)
    {
        _context.Payments.Update(payment);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Payment>> GetAllAsync()
    {
        return await _context.Payments.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Payments.AnyAsync(x => x.Id == id);
    }
}
