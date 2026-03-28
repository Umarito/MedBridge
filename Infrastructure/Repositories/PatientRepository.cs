using Microsoft.EntityFrameworkCore;
using Dapper;

public class PatientRepository(ApplicationDbContext applicationDBContext) : IPatientRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<Patient?> GetByIdAsync(int id)
    {
        return await _context.Patients.FindAsync(id);
    }

    public async Task<Patient?> GetByUserIdAsync(string userId)
    {
        return await _context.Patients.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId);
    }

    public async Task<PatientWithUserDto?> GetWithUserAsync(int patientId)
    {
        if (IsInMemory())
        {
            var patient = await _context.Patients.AsNoTracking().FirstOrDefaultAsync(x => x.Id == patientId);
            if (patient == null) return null;
            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == patient.UserId);
            if (user == null) return null;
            return new PatientWithUserDto
            {
                Id = patient.Id,
                UserId = patient.UserId,
                BloodType = patient.BloodType,
                Height = patient.Height,
                Weight = patient.Weight,
                Allergies = patient.Allergies,
                ChronicDiseases = patient.ChronicDiseases,
                EmergencyContactName = patient.EmergencyContactName,
                EmergencyContactPhone = patient.EmergencyContactPhone,
                IsMigrantFamilyMember = patient.IsMigrantFamilyMember,
                FirstName = user.FirstName,
                LastName = user.LastName,
                MiddleName = user.MiddleName,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender,
                PhoneNumber = user.PhoneNumber,
                Email = user.Email,
                AvatarUrl = user.AvatarUrl,
                Role = user.Role,
                Language = user.Language,
                IsActive = user.IsActive,
                IsPhoneVerified = user.IsPhoneVerified
            };
        }
        var sql = """
select p."Id", p."UserId", p."BloodType", p."Height", p."Weight", p."Allergies", p."ChronicDiseases",
       p."EmergencyContactName", p."EmergencyContactPhone", p."IsMigrantFamilyMember",
       u."FirstName", u."LastName", u."MiddleName", u."DateOfBirth", u."Gender", u."PhoneNumber", u."Email",
       u."AvatarUrl", u."Role", u."Language", u."IsActive", u."IsPhoneVerified"
from "Patients" p
join "AspNetUsers" u on u."Id" = p."UserId"
where p."Id" = @patientId
""";
        var conn = _context.Database.GetDbConnection();
        return await conn.QueryFirstOrDefaultAsync<PatientWithUserDto>(sql, new { patientId });
    }

    public async Task CreateAsync(Patient patient)
    {
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Patient patient)
    {
        _context.Patients.Update(patient);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient != null)
        {
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Patient>> GetAllAsync()
    {
        return await _context.Patients.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Patients.AnyAsync(x => x.Id == id);
    }
}
