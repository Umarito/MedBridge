using Microsoft.EntityFrameworkCore;
using Dapper;

public class AppointmentRepository(ApplicationDbContext applicationDBContext) : IAppointmentRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _context.Appointments.FindAsync(id);
    }

    public async Task<AppointmentDetailsDto?> GetWithDetailsAsync(int id)
    {
        if (IsInMemory())
        {
            var appointment = await _context.Appointments.AsNoTracking()
                .Include(x => x.Doctor).ThenInclude(d => d!.User)
                .Include(x => x.Doctor).ThenInclude(d => d!.Specialization)
                .Include(x => x.Patient).ThenInclude(p => p!.User)
                .Include(x => x.Clinic)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (appointment == null) return null;

            return new AppointmentDetailsDto
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                ClinicId = appointment.ClinicId,
                FamilyMemberId = appointment.FamilyMemberId,
                ScheduledAt = appointment.ScheduledAt,
                Type = appointment.Type,
                Status = appointment.Status,
                Reason = appointment.Reason,
                Notes = appointment.Notes,
                CancellationReason = appointment.CancellationReason,
                Price = appointment.Price,
                DoctorFirstName = appointment.Doctor?.User?.FirstName,
                DoctorLastName = appointment.Doctor?.User?.LastName,
                DoctorMiddleName = appointment.Doctor?.User?.MiddleName,
                DoctorPhoneNumber = appointment.Doctor?.User?.PhoneNumber,
                DoctorEmail = appointment.Doctor?.User?.Email,
                DoctorAvatarUrl = appointment.Doctor?.User?.AvatarUrl,
                DoctorSpecializationNameRus = appointment.Doctor?.Specialization?.NameRus,
                PatientFirstName = appointment.Patient?.User?.FirstName,
                PatientLastName = appointment.Patient?.User?.LastName,
                PatientMiddleName = appointment.Patient?.User?.MiddleName,
                PatientPhoneNumber = appointment.Patient?.User?.PhoneNumber,
                PatientEmail = appointment.Patient?.User?.Email,
                PatientAvatarUrl = appointment.Patient?.User?.AvatarUrl,
                ClinicName = appointment.Clinic?.Name,
                ClinicAddress = appointment.Clinic?.Address,
                ClinicCity = appointment.Clinic?.City,
                ClinicPhoneNumber = appointment.Clinic?.PhoneNumber
            };
        }
        var sql = """
select a."Id", a."PatientId", a."DoctorId", a."ClinicId", a."FamilyMemberId", a."ScheduledAt", a."Type", a."Status",
       a."Reason", a."Notes", a."CancellationReason", a."Price",
       du."FirstName" as "DoctorFirstName", du."LastName" as "DoctorLastName", du."MiddleName" as "DoctorMiddleName",
       du."PhoneNumber" as "DoctorPhoneNumber", du."Email" as "DoctorEmail", du."AvatarUrl" as "DoctorAvatarUrl",
       s."NameRus" as "DoctorSpecializationNameRus",
       pu."FirstName" as "PatientFirstName", pu."LastName" as "PatientLastName", pu."MiddleName" as "PatientMiddleName",
       pu."PhoneNumber" as "PatientPhoneNumber", pu."Email" as "PatientEmail", pu."AvatarUrl" as "PatientAvatarUrl",
       c."Name" as "ClinicName", c."Address" as "ClinicAddress", c."City" as "ClinicCity", c."PhoneNumber" as "ClinicPhoneNumber"
from "Appointments" a
join "Doctors" d on d."Id" = a."DoctorId"
join "AspNetUsers" du on du."Id" = d."UserId"
join "Patients" p on p."Id" = a."PatientId"
join "AspNetUsers" pu on pu."Id" = p."UserId"
left join "Specializations" s on s."Id" = d."SpecializationId"
left join "Clinics" c on c."Id" = a."ClinicId"
where a."Id" = @id
""";
        var conn = _context.Database.GetDbConnection();
        return await conn.QueryFirstOrDefaultAsync<AppointmentDetailsDto>(sql, new { id });
    }

    public async Task<PagedResult<Appointment>> GetByPatientAsync(int patientId, AppointmentStatus? status, int page, int size)
    {
        page = page <= 0 ? 1 : page;
        size = size <= 0 ? 10 : size;

        IQueryable<Appointment> query = _context.Appointments.AsNoTracking().Where(x => x.PatientId == patientId);
        if (status != null)
            query = query.Where(x => x.Status == status);

        var totalCount = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.ScheduledAt)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(totalCount / (double)size);
        return new PagedResult<Appointment>
        {
            Items = items,
            Page = page,
            PageSize = size,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<List<Appointment>> GetByDoctorAsync(int doctorId, DateTime date)
    {
        var from = date.Date;
        var to = from.AddDays(1);
        return await _context.Appointments.AsNoTracking()
            .Where(x => x.DoctorId == doctorId && x.ScheduledAt >= from && x.ScheduledAt < to)
            .OrderBy(x => x.ScheduledAt)
            .ToListAsync();
    }

    public async Task<List<Appointment>> GetUpcomingByPatientAsync(int patientId)
    {
        var now = DateTime.UtcNow;
        return await _context.Appointments.AsNoTracking()
            .Where(x => x.PatientId == patientId && x.ScheduledAt >= now &&
                        (x.Status == AppointmentStatus.Pending || x.Status == AppointmentStatus.Confirmed))
            .OrderBy(x => x.ScheduledAt)
            .Take(5)
            .ToListAsync();
    }

    public async Task CreateAsync(Appointment appointment)
    {
        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(int id, AppointmentStatus status)
    {
        if (IsInMemory())
        {
            var appointment = await _context.Appointments.FirstOrDefaultAsync(x => x.Id == id);
            if (appointment != null)
            {
                appointment.Status = status;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Appointments.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, status));
    }

    public async Task CancelAsync(int id, string reason)
    {
        if (IsInMemory())
        {
            var appointment = await _context.Appointments.FirstOrDefaultAsync(x => x.Id == id);
            if (appointment != null)
            {
                appointment.Status = AppointmentStatus.Cancelled;
                appointment.CancellationReason = reason;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Appointments.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Status, AppointmentStatus.Cancelled)
                .SetProperty(x => x.CancellationReason, reason));
    }

    public async Task<bool> HasConflictAsync(int doctorId, DateTime scheduledAt)
    {
        return await _context.Appointments.AsNoTracking()
            .AnyAsync(x => x.DoctorId == doctorId && x.ScheduledAt == scheduledAt &&
            (x.Status == AppointmentStatus.Pending || x.Status == AppointmentStatus.Confirmed));
    }

    public async Task DeleteAsync(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment != null)
        {
            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(Appointment appointment)
    {
        _context.Appointments.Update(appointment);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Appointment>> GetAllAsync()
    {
        return await _context.Appointments.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Appointments.AnyAsync(x => x.Id == id);
    }
}
