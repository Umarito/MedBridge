using Microsoft.EntityFrameworkCore;
using Dapper;

public class PrescriptionRepository(ApplicationDbContext applicationDBContext) : IPrescriptionRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<Prescription?> GetByIdAsync(int id)
    {
        return await _context.Prescriptions.FindAsync(id);
    }

    public async Task<PrescriptionDto?> GetWithItemsAsync(int id)
    {
        if (IsInMemory())
        {
            var prescriptionInMemory = await _context.Prescriptions.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (prescriptionInMemory == null) return null;
            var itemsInMemory = await _context.PrescriptionItems.AsNoTracking()
                .Where(x => x.PrescriptionId == id)
                .Select(i => new GetPrescriptionItemDto
                {
                    Id = i.Id,
                    CreatedAt = i.CreatedAt,
                    UpdatedAt = i.UpdatedAt,
                    PrescriptionId = i.PrescriptionId,
                    DrugName = i.DrugName,
                    DrugId = i.DrugId,
                    Dosage = i.Dosage,
                    Frequency = i.Frequency,
                    DurationDays = i.DurationDays,
                    Instructions = i.Instructions,
                    Quantity = i.Quantity
                }).ToListAsync();
            return new PrescriptionDto
            {
                Id = prescriptionInMemory.Id,
                ConsultationId = prescriptionInMemory.ConsultationId,
                DoctorId = prescriptionInMemory.DoctorId,
                PatientId = prescriptionInMemory.PatientId,
                IssuedAt = prescriptionInMemory.IssuedAt,
                ExpiresAt = prescriptionInMemory.ExpiresAt,
                Status = prescriptionInMemory.Status,
                Notes = prescriptionInMemory.Notes,
                QrCode = prescriptionInMemory.QrCode,
                Items = itemsInMemory
            };
        }
        var sql = "select * from \"Prescriptions\" where \"Id\" = @id";
        var conn = _context.Database.GetDbConnection();
        var prescription = await conn.QueryFirstOrDefaultAsync<PrescriptionDto>(sql, new { id });
        if (prescription == null) return null;

        var itemsSql = "select i.\"Id\", i.\"CreatedAt\", i.\"UpdatedAt\", i.\"PrescriptionId\", i.\"DrugName\", i.\"DrugId\", i.\"Dosage\", i.\"Frequency\", i.\"DurationDays\", i.\"Instructions\", i.\"Quantity\" from \"PrescriptionItems\" i where i.\"PrescriptionId\" = @id";
        var items = await conn.QueryAsync<GetPrescriptionItemDto>(itemsSql, new { id });
        prescription.Items = items.ToList();
        return prescription;
    }

    public async Task<List<Prescription>> GetByPatientAsync(int patientId)
    {
        return await _context.Prescriptions.AsNoTracking().Where(x => x.PatientId == patientId).ToListAsync();
    }

    public async Task<List<Prescription>> GetActiveByPatientAsync(int patientId)
    {
        var now = DateTime.UtcNow;
        return await _context.Prescriptions.AsNoTracking()
            .Where(x => x.PatientId == patientId && x.Status == PrescriptionStatus.Active && x.ExpiresAt > now)
            .ToListAsync();
    }

    public async Task<Prescription?> GetByConsultationAsync(int consultationId)
    {
        return await _context.Prescriptions.AsNoTracking().FirstOrDefaultAsync(x => x.ConsultationId == consultationId);
    }

    public async Task CreateWithItemsAsync(Prescription prescription, List<PrescriptionItem> items)
    {
        if (IsInMemory())
        {
            _context.Prescriptions.Add(prescription);
            await _context.SaveChangesAsync();

            if (items.Count > 0)
            {
                foreach (var item in items)
                    item.PrescriptionId = prescription.Id;
                _context.PrescriptionItems.AddRange(items);
                await _context.SaveChangesAsync();
            }
            return;
        }
        using var tx = await _context.Database.BeginTransactionAsync();
        _context.Prescriptions.Add(prescription);
        await _context.SaveChangesAsync();

        if (items.Count > 0)
        {
            foreach (var item in items)
                item.PrescriptionId = prescription.Id;
            _context.PrescriptionItems.AddRange(items);
            await _context.SaveChangesAsync();
        }

        await tx.CommitAsync();
    }

    public async Task UpdateStatusAsync(int id, PrescriptionStatus status)
    {
        if (IsInMemory())
        {
            var prescription = await _context.Prescriptions.FirstOrDefaultAsync(x => x.Id == id);
            if (prescription != null)
            {
                prescription.Status = status;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Prescriptions.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, status));
    }

    public async Task AddAsync(Prescription prescription)
    {
        _context.Prescriptions.Add(prescription);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Prescriptions.FindAsync(id);
        if (entity != null)
        {
            _context.Prescriptions.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(Prescription prescription)
    {
        _context.Prescriptions.Update(prescription);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Prescription>> GetAllAsync()
    {
        return await _context.Prescriptions.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Prescriptions.AnyAsync(x => x.Id == id);
    }
}
