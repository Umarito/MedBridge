using Microsoft.EntityFrameworkCore;

public class DoctorScheduleRepository(ApplicationDbContext applicationDBContext) : IDoctorScheduleRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;

    public async Task<List<DoctorSchedule>> GetByDoctorIdAsync(int doctorId)
    {
        return await _context.DoctorSchedules.AsNoTracking().Where(x => x.DoctorId == doctorId).ToListAsync();
    }

    public async Task<DoctorSchedule?> GetByDoctorAndDayAsync(int doctorId, DayOfWeek day)
    {
        return await _context.DoctorSchedules.AsNoTracking().FirstOrDefaultAsync(x => x.DoctorId == doctorId && x.DayOfWeek == day);
    }

    public async Task UpsertAsync(DoctorSchedule schedule)
    {
        var existing = await _context.DoctorSchedules.FirstOrDefaultAsync(x => x.DoctorId == schedule.DoctorId && x.DayOfWeek == schedule.DayOfWeek);
        if (existing == null)
        {
            _context.DoctorSchedules.Add(schedule);
        }
        else
        {
            existing.StartTime = schedule.StartTime;
            existing.EndTime = schedule.EndTime;
            existing.SlotDurationMinutes = schedule.SlotDurationMinutes;
            existing.IsActive = schedule.IsActive;
            _context.DoctorSchedules.Update(existing);
        }
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _context.DoctorSchedules.FindAsync(id);
        if (item == null) return;
        _context.DoctorSchedules.Remove(item);
        await _context.SaveChangesAsync();
    }

    public async Task ActivateAsync(int id)
    {
        var item = await _context.DoctorSchedules.FindAsync(id);
        if (item != null)
        {
            item.IsActive = true;
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeactivateAsync(int id)
    {
        var item = await _context.DoctorSchedules.FindAsync(id);
        if (item != null)
        {
            item.IsActive = false;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<DoctorSchedule>> GetAllAsync()
    {
        return await _context.DoctorSchedules.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.DoctorSchedules.AnyAsync(x => x.Id == id);
    }

    public async Task AddAsync(DoctorSchedule doctor)
    {
        _context.DoctorSchedules.Add(doctor);
        await _context.SaveChangesAsync();
    }
}
