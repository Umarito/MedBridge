using Microsoft.EntityFrameworkCore;
using Dapper;
using System.Collections;

public class MedicalRecordRepository(ApplicationDbContext applicationDBContext) : IMedicalRecordRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<MedicalRecord?> GetByIdAsync(int id)
    {
        return await _context.MedicalRecords.FindAsync(id);
    }

    public async Task<IEnumerable<MedicalRecord>> GetByPatientAsync(int patientId, MedicalRecordType? type)
    {
        IQueryable<MedicalRecord> query = _context.MedicalRecords.AsNoTracking().Where(x => x.PatientId == patientId);
        if (type != null)
            query = query.Where(x => x.Type == type);
        return await query.ToListAsync();
    }

    public async Task<IEnumerable<MedicalRecord>> GetSharedWithDoctorAsync(int patientId)
    {
        return await _context.MedicalRecords.AsNoTracking().Where(x => x.PatientId == patientId && x.IsSharedWithDoctor).ToListAsync();
    }

    public async Task<IEnumerable<MedicalRecord>> GetByConsultationAsync(int consultationId)
    {
        return await _context.MedicalRecords.AsNoTracking().Where(x => x.ConsultationId == consultationId).ToListAsync();
    }

    public async Task<MedicalRecord> CreateAsync(MedicalRecord record)
    {
        _context.MedicalRecords.Add(record);
        await _context.SaveChangesAsync();
        return record;
    }

    public async Task UpdateShareStatusAsync(int id, bool isShared)
    {
        if (IsInMemory())
        {
            var record = await _context.MedicalRecords.FirstOrDefaultAsync(x => x.Id == id);
            if (record != null)
            {
                record.IsSharedWithDoctor = isShared;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.MedicalRecords.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsSharedWithDoctor, isShared));
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _context.MedicalRecords.FindAsync(id);
        if (item == null) return;
        _context.MedicalRecords.Remove(item);
        await _context.SaveChangesAsync();
    }

    public async Task<long> GetTotalSizeByPatientAsync(int patientId)
    {
        if (IsInMemory())
        {
            return await _context.MedicalRecords.AsNoTracking()
                .Where(x => x.PatientId == patientId)
                .SumAsync(x => x.FileSize ?? 0);
        }
        var sql = "select coalesce(sum(\"FileSize\"),0) from \"MedicalRecords\" where \"PatientId\" = @patientId";
        var conn = _context.Database.GetDbConnection();
        return await conn.ExecuteScalarAsync<long>(sql, new { patientId });
    }

    public async Task UpdateAsync(MedicalRecord record)
    {
        _context.MedicalRecords.Update(record);
        await _context.SaveChangesAsync();
    }

    public async Task<List<MedicalRecord>> GetAllAsync()
    {
        return await _context.MedicalRecords.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.MedicalRecords.AnyAsync(x => x.Id == id);
    }
}
