using Microsoft.EntityFrameworkCore;
using Dapper;

public class ConsultationRepository(ApplicationDbContext applicationDBContext) : IConsultationRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<Consultation?> GetByIdAsync(int id)
    {
        return await _context.Consultations.FindAsync(id);
    }

    public async Task<Consultation?> GetByAppointmentIdAsync(int appointmentId)
    {
        return await _context.Consultations.AsNoTracking().FirstOrDefaultAsync(x => x.AppointmentId == appointmentId);
    }

    public async Task<ConsultationWithMessagesDto?> GetWithMessagesAsync(int id)
    {
        if (IsInMemory())
        {
            var consultation = await _context.Consultations.AsNoTracking()
                .Include(x => x.Doctor).ThenInclude(d => d!.User)
                .Include(x => x.Patient).ThenInclude(p => p!.User)
                .Include(x => x.Messages)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (consultation == null) return null;

            var dtoInMemory = new ConsultationWithMessagesDto
            {
                Id = consultation.Id,
                AppointmentId = consultation.AppointmentId,
                DoctorId = consultation.DoctorId,
                PatientId = consultation.PatientId,
                StartedAt = consultation.StartedAt,
                EndedAt = consultation.EndedAt,
                DurationMinutes = consultation.DurationMinutes,
                Status = consultation.Status,
                DoctorNotes = consultation.DoctorNotes,
                Diagnosis = consultation.Diagnosis,
                Recommendations = consultation.Recommendations,
                VideoRoomId = consultation.VideoRoomId,
                DoctorFirstName = consultation.Doctor?.User?.FirstName,
                DoctorLastName = consultation.Doctor?.User?.LastName,
                DoctorMiddleName = consultation.Doctor?.User?.MiddleName,
                DoctorAvatarUrl = consultation.Doctor?.User?.AvatarUrl,
                PatientFirstName = consultation.Patient?.User?.FirstName,
                PatientLastName = consultation.Patient?.User?.LastName,
                PatientMiddleName = consultation.Patient?.User?.MiddleName,
                PatientAvatarUrl = consultation.Patient?.User?.AvatarUrl,
                Messages = consultation.Messages?.OrderByDescending(m => m.SentAt)
                    .Take(50)
                    .Select(m => new GetMessageDto
                    {
                        Id = m.Id,
                        CreatedAt = m.CreatedAt,
                        UpdatedAt = m.UpdatedAt,
                        ConsultationId = m.ConsultationId,
                        SenderId = m.SenderId,
                        SenderRole = m.SenderRole,
                        Content = m.Content,
                        Type = m.Type,
                        AttachmentUrl = m.AttachmentUrl,
                        SentAt = m.SentAt,
                        IsRead = m.IsRead
                    }).ToList() ?? new List<GetMessageDto>()
            };
            return dtoInMemory;
        }
        var sql = """
select c."Id", c."AppointmentId", c."DoctorId", c."PatientId", c."StartedAt", c."EndedAt", c."DurationMinutes",
       c."Status", c."DoctorNotes", c."Diagnosis", c."Recommendations", c."VideoRoomId",
       du."FirstName" as "DoctorFirstName", du."LastName" as "DoctorLastName", du."MiddleName" as "DoctorMiddleName", du."AvatarUrl" as "DoctorAvatarUrl",
       pu."FirstName" as "PatientFirstName", pu."LastName" as "PatientLastName", pu."MiddleName" as "PatientMiddleName", pu."AvatarUrl" as "PatientAvatarUrl"
from "Consultations" c
join "Doctors" d on d."Id" = c."DoctorId"
join "AspNetUsers" du on du."Id" = d."UserId"
join "Patients" p on p."Id" = c."PatientId"
join "AspNetUsers" pu on pu."Id" = p."UserId"
where c."Id" = @id
""";
        var conn = _context.Database.GetDbConnection();
        var dto = await conn.QueryFirstOrDefaultAsync<ConsultationWithMessagesDto>(sql, new { id });
        if (dto == null) return null;

        var msgSql = """
select m."Id", m."CreatedAt", m."UpdatedAt", m."ConsultationId", m."SenderId", m."SenderRole", m."Content", m."Type", m."AttachmentUrl", m."SentAt", m."IsRead"
from "Messages" m
where m."ConsultationId" = @id
order by m."SentAt" desc
limit 50
""";
        var messages = await conn.QueryAsync<GetMessageDto>(msgSql, new { id });
        dto.Messages = messages.ToList();
        return dto;
    }

    public async Task<PagedResult<ConsultationDto>> GetHistoryByPatientAsync(int patientId, int page, int size)
    {
        if (IsInMemory())
        {
            page = page <= 0 ? 1 : page;
            size = size <= 0 ? 10 : size;

            var query = _context.Consultations.AsNoTracking()
                .Where(x => x.PatientId == patientId)
                .Include(x => x.Doctor).ThenInclude(d => d!.User)
                .Include(x => x.Doctor).ThenInclude(d => d!.Specialization)
                .Include(x => x.Patient).ThenInclude(p => p!.User);

            var totalCountInMemory = await query.CountAsync();
            var itemsInMemory = await query.OrderByDescending(x => x.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new ConsultationDto
                {
                    Id = x.Id,
                    AppointmentId = x.AppointmentId,
                    DoctorId = x.DoctorId,
                    PatientId = x.PatientId,
                    StartedAt = x.StartedAt,
                    EndedAt = x.EndedAt,
                    DurationMinutes = x.DurationMinutes,
                    Status = x.Status,
                    DoctorNotes = x.DoctorNotes,
                    Diagnosis = x.Diagnosis,
                    Recommendations = x.Recommendations,
                    VideoRoomId = x.VideoRoomId,
                    DoctorFirstName = x.Doctor.User.FirstName,
                    DoctorLastName = x.Doctor.User.LastName,
                    DoctorMiddleName = x.Doctor.User.MiddleName,
                    DoctorAvatarUrl = x.Doctor.User.AvatarUrl,
                    DoctorSpecializationNameRus = x.Doctor.Specialization.NameRus,
                    PatientFirstName = x.Patient.User.FirstName,
                    PatientLastName = x.Patient.User.LastName,
                    PatientMiddleName = x.Patient.User.MiddleName,
                    PatientAvatarUrl = x.Patient.User.AvatarUrl
                }).ToListAsync();

            var totalPagesInMemory = (int)Math.Ceiling(totalCountInMemory / (double)size);
            return new PagedResult<ConsultationDto>
            {
                Items = itemsInMemory,
                Page = page,
                PageSize = size,
                TotalCount = totalCountInMemory,
                TotalPages = totalPagesInMemory
            };
        }
        page = page <= 0 ? 1 : page;
        size = size <= 0 ? 10 : size;

        var sql = """
select c."Id", c."AppointmentId", c."DoctorId", c."PatientId", c."StartedAt", c."EndedAt", c."DurationMinutes",
       c."Status", c."DoctorNotes", c."Diagnosis", c."Recommendations", c."VideoRoomId",
       du."FirstName" as "DoctorFirstName", du."LastName" as "DoctorLastName", du."MiddleName" as "DoctorMiddleName", du."AvatarUrl" as "DoctorAvatarUrl",
       s."NameRus" as "DoctorSpecializationNameRus",
       pu."FirstName" as "PatientFirstName", pu."LastName" as "PatientLastName", pu."MiddleName" as "PatientMiddleName", pu."AvatarUrl" as "PatientAvatarUrl"
from "Consultations" c
join "Doctors" d on d."Id" = c."DoctorId"
join "AspNetUsers" du on du."Id" = d."UserId"
left join "Specializations" s on s."Id" = d."SpecializationId"
join "Patients" p on p."Id" = c."PatientId"
join "AspNetUsers" pu on pu."Id" = p."UserId"
where c."PatientId" = @patientId
""";
        var conn = _context.Database.GetDbConnection();
        var countSql = "select count(*) from (" + sql + ") q";
        var totalCount = await conn.ExecuteScalarAsync<int>(countSql, new { patientId });

        var pagedSql = sql + " order by c.\"Id\" desc limit @Take offset @Skip";
        var items = (await conn.QueryAsync<ConsultationDto>(pagedSql, new { patientId, Take = size, Skip = (page - 1) * size })).ToList();
        var totalPages = (int)Math.Ceiling(totalCount / (double)size);

        return new PagedResult<ConsultationDto>
        {
            Items = items,
            Page = page,
            PageSize = size,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<PagedResult<ConsultationDto>> GetHistoryByDoctorAsync(int doctorId, int page, int size)
    {
        if (IsInMemory())
        {
            page = page <= 0 ? 1 : page;
            size = size <= 0 ? 10 : size;

            var query = _context.Consultations.AsNoTracking()
                .Where(x => x.DoctorId == doctorId)
                .Include(x => x.Doctor).ThenInclude(d => d!.User)
                .Include(x => x.Doctor).ThenInclude(d => d!.Specialization)
                .Include(x => x.Patient).ThenInclude(p => p!.User);

            var totalCountInMemory = await query.CountAsync();
            var itemsInMemory = await query.OrderByDescending(x => x.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new ConsultationDto
                {
                    Id = x.Id,
                    AppointmentId = x.AppointmentId,
                    DoctorId = x.DoctorId,
                    PatientId = x.PatientId,
                    StartedAt = x.StartedAt,
                    EndedAt = x.EndedAt,
                    DurationMinutes = x.DurationMinutes,
                    Status = x.Status,
                    DoctorNotes = x.DoctorNotes,
                    Diagnosis = x.Diagnosis,
                    Recommendations = x.Recommendations,
                    VideoRoomId = x.VideoRoomId,
                    DoctorFirstName = x.Doctor.User.FirstName,
                    DoctorLastName = x.Doctor.User.LastName,
                    DoctorMiddleName = x.Doctor.User.MiddleName,
                    DoctorAvatarUrl = x.Doctor.User.AvatarUrl,
                    DoctorSpecializationNameRus = x.Doctor.Specialization.NameRus,
                    PatientFirstName = x.Patient.User.FirstName,
                    PatientLastName = x.Patient.User.LastName,
                    PatientMiddleName = x.Patient.User.MiddleName,
                    PatientAvatarUrl = x.Patient.User.AvatarUrl
                }).ToListAsync();

            var totalPagesInMemory = (int)Math.Ceiling(totalCountInMemory / (double)size);
            return new PagedResult<ConsultationDto>
            {
                Items = itemsInMemory,
                Page = page,
                PageSize = size,
                TotalCount = totalCountInMemory,
                TotalPages = totalPagesInMemory
            };
        }
        page = page <= 0 ? 1 : page;
        size = size <= 0 ? 10 : size;

        var sql = """
select c."Id", c."AppointmentId", c."DoctorId", c."PatientId", c."StartedAt", c."EndedAt", c."DurationMinutes",
       c."Status", c."DoctorNotes", c."Diagnosis", c."Recommendations", c."VideoRoomId",
       du."FirstName" as "DoctorFirstName", du."LastName" as "DoctorLastName", du."MiddleName" as "DoctorMiddleName", du."AvatarUrl" as "DoctorAvatarUrl",
       s."NameRus" as "DoctorSpecializationNameRus",
       pu."FirstName" as "PatientFirstName", pu."LastName" as "PatientLastName", pu."MiddleName" as "PatientMiddleName", pu."AvatarUrl" as "PatientAvatarUrl"
from "Consultations" c
join "Doctors" d on d."Id" = c."DoctorId"
join "AspNetUsers" du on du."Id" = d."UserId"
left join "Specializations" s on s."Id" = d."SpecializationId"
join "Patients" p on p."Id" = c."PatientId"
join "AspNetUsers" pu on pu."Id" = p."UserId"
where c."DoctorId" = @doctorId
""";
        var conn = _context.Database.GetDbConnection();
        var countSql = "select count(*) from (" + sql + ") q";
        var totalCount = await conn.ExecuteScalarAsync<int>(countSql, new { doctorId });

        var pagedSql = sql + " order by c.\"Id\" desc limit @Take offset @Skip";
        var items = (await conn.QueryAsync<ConsultationDto>(pagedSql, new { doctorId, Take = size, Skip = (page - 1) * size })).ToList();
        var totalPages = (int)Math.Ceiling(totalCount / (double)size);

        return new PagedResult<ConsultationDto>
        {
            Items = items,
            Page = page,
            PageSize = size,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task CreateAsync(Consultation consultation)
    {
        _context.Consultations.Add(consultation);
        await _context.SaveChangesAsync();
    }

    public async Task StartAsync(int id)
    {
        var now = DateTime.UtcNow;
        if (IsInMemory())
        {
            var entity = await _context.Consultations.FirstOrDefaultAsync(x => x.Id == id);
            if (entity != null)
            {
                entity.StartedAt = now;
                entity.Status = ConsultationStatus.Active;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Consultations.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.StartedAt, now)
                .SetProperty(x => x.Status, ConsultationStatus.Active));
    }

    public async Task EndAsync(int id)
    {
        var entity = await _context.Consultations.FindAsync(id);
        if (entity == null) return;
        var now = DateTime.UtcNow;
        entity.EndedAt = now;
        if (entity.StartedAt != null)
            entity.DurationMinutes = (int)Math.Round((now - entity.StartedAt.Value).TotalMinutes);
        entity.Status = ConsultationStatus.Completed;
        _context.Consultations.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateNotesAsync(int id, string notes, string? diagnosis, string? recommendations)
    {
        if (IsInMemory())
        {
            var entity = await _context.Consultations.FirstOrDefaultAsync(x => x.Id == id);
            if (entity != null)
            {
                entity.DoctorNotes = notes;
                entity.Diagnosis = diagnosis;
                entity.Recommendations = recommendations;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Consultations.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.DoctorNotes, notes)
                .SetProperty(x => x.Diagnosis, diagnosis)
                .SetProperty(x => x.Recommendations, recommendations));
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Consultations.FindAsync(id);
        if (entity != null)
        {
            _context.Consultations.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(Consultation consultation)
    {
        _context.Consultations.Update(consultation);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Consultation>> GetAllAsync()
    {
        return await _context.Consultations.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Consultations.AnyAsync(x => x.Id == id);
    }
}
