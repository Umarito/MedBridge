using Microsoft.EntityFrameworkCore;

public class DiagnosisRepository(ApplicationDbContext applicationDBContext) : IDiagnosisRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;
    public async Task<List<Diagnosis>> GetByPatientAsync(int patientId)
    {
        return await _context.Diagnoses.AsNoTracking().Where(x => x.PatientId == patientId).ToListAsync();
    }

    public async Task<List<Diagnosis>> GetActiveByPatientAsync(int patientId)
    {
        return await _context.Diagnoses.AsNoTracking().Where(x => x.PatientId == patientId && x.Status == DiagnosisStatus.Active).ToListAsync();
    }

    public async Task CreateAsync(Diagnosis diagnosis)
    {
        _context.Diagnoses.Add(diagnosis);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(int id, DiagnosisStatus status)
    {
        if (IsInMemory())
        {
            var diagnosis = await _context.Diagnoses.FirstOrDefaultAsync(x => x.Id == id);
            if (diagnosis != null)
            {
                diagnosis.Status = status;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Diagnoses.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, status));
    }

    public async Task DeleteAsync(int id)
    {
        var diagnosis = await _context.Diagnoses.FindAsync(id);
        if (diagnosis != null)
        {
            _context.Diagnoses.Remove(diagnosis);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<Diagnosis?> GetByIdAsync(int id)
    {
        return await _context.Diagnoses.FindAsync(id);
    }

    public async Task<List<Diagnosis>> GetAllAsync()
    {
        return await _context.Diagnoses.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Diagnoses.AnyAsync(x => x.Id == id);
    }
}
