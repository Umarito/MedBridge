using Microsoft.EntityFrameworkCore;
using Dapper;
using System.Text;

public class DoctorRepository(ApplicationDbContext applicationDBContext) : IDoctorRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<Doctor?> GetByIdAsync(int id)
    {
        return await _context.Doctors.FindAsync(id);
    }

    public async Task<DoctorDetailsDto?> GetWithDetailsAsync(int id)
    {
        if (IsInMemory())
        {
            var doctor = await _context.Doctors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (doctor == null) return null;
            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == doctor.UserId);
            var spec = await _context.Specializations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == doctor.SpecializationId);
            var clinic = doctor.ClinicId != null ? await _context.Clinics.AsNoTracking().FirstOrDefaultAsync(x => x.Id == doctor.ClinicId) : null;

            return new DoctorDetailsDto
            {
                Id = doctor.Id,
                UserId = doctor.UserId,
                SpecializationId = doctor.SpecializationId,
                ClinicId = doctor.ClinicId,
                LicenseNumber = doctor.LicenseNumber,
                ExperienceYears = doctor.ExperienceYears,
                Education = doctor.Education,
                About = doctor.About,
                ConsultationPrice = doctor.ConsultationPrice,
                IsAvailableOnline = doctor.IsAvailableOnline,
                IsVerified = doctor.IsVerified,
                Rating = doctor.Rating,
                TotalReviews = doctor.TotalReviews,
                TotalConsultations = doctor.TotalConsultations,
                FirstName = user?.FirstName ?? string.Empty,
                LastName = user?.LastName ?? string.Empty,
                MiddleName = user?.MiddleName,
                DateOfBirth = user?.DateOfBirth,
                Gender = user?.Gender ?? Gender.Male,
                PhoneNumber = user?.PhoneNumber,
                Email = user?.Email,
                AvatarUrl = user?.AvatarUrl,
                Role = user?.Role ?? UserRole.Patient,
                Language = user?.Language ?? Language.Russian,
                UserIsActive = user?.IsActive ?? false,
                IsPhoneVerified = user?.IsPhoneVerified ?? false,
                SpecializationNameRus = spec?.NameRus,
                SpecializationNameTj = spec?.NameTj,
                SpecializationNameUz = spec?.NameUz,
                SpecializationIconUrl = spec?.IconUrl,
                SpecializationIsActive = spec?.IsActive,
                ClinicName = clinic?.Name,
                ClinicAddress = clinic?.Address,
                ClinicPhoneNumber = clinic?.PhoneNumber,
                ClinicEmail = clinic?.Email,
                ClinicDescription = clinic?.Description,
                ClinicLogoUrl = clinic?.LogoUrl,
                ClinicLatitude = clinic?.Latitude,
                ClinicLongitude = clinic?.Longitude,
                ClinicIsVerified = clinic?.IsVerified,
                ClinicIsActive = clinic?.IsActive,
                ClinicCity = clinic?.City
            };
        }
        var sql = """
select d."Id", d."UserId", d."SpecializationId", d."ClinicId", d."LicenseNumber", d."ExperienceYears", d."Education",
       d."About", d."ConsultationPrice", d."IsAvailableOnline", d."IsVerified", d."Rating", d."TotalReviews", d."TotalConsultations",
       u."FirstName", u."LastName", u."MiddleName", u."DateOfBirth", u."Gender", u."PhoneNumber", u."Email", u."AvatarUrl", u."Role",
       u."Language", u."IsActive" as "UserIsActive", u."IsPhoneVerified",
       s."NameRus" as "SpecializationNameRus", s."NameTj" as "SpecializationNameTj", s."NameUz" as "SpecializationNameUz",
       s."IconUrl" as "SpecializationIconUrl", s."IsActive" as "SpecializationIsActive",
       c."Name" as "ClinicName", c."Address" as "ClinicAddress", c."PhoneNumber" as "ClinicPhoneNumber",
       c."Email" as "ClinicEmail", c."Description" as "ClinicDescription", c."LogoUrl" as "ClinicLogoUrl",
       c."Latitude" as "ClinicLatitude", c."Longitude" as "ClinicLongitude", c."IsVerified" as "ClinicIsVerified",
       c."IsActive" as "ClinicIsActive", c."City" as "ClinicCity"
from "Doctors" d
join "AspNetUsers" u on u."Id" = d."UserId"
left join "Specializations" s on s."Id" = d."SpecializationId"
left join "Clinics" c on c."Id" = d."ClinicId"
where d."Id" = @id
""";
        var conn = _context.Database.GetDbConnection();
        return await conn.QueryFirstOrDefaultAsync<DoctorDetailsDto>(sql, new { id });
    }

    public async Task<PagedResult<DoctorDto>> GetPagedAsync(DoctorFilter filter, PagedQuery pagedQuery)
    {
        if (IsInMemory())
        {
            var pageInMemory = pagedQuery.Page <= 0 ? 1 : pagedQuery.Page;
            var pageSizeInMemory = pagedQuery.PageSize <= 0 ? 10 : pagedQuery.PageSize;

            var query =
                from d in _context.Doctors.AsNoTracking()
                join u in _context.Users.AsNoTracking() on d.UserId equals u.Id
                join s in _context.Specializations.AsNoTracking() on d.SpecializationId equals s.Id into sj
                from s in sj.DefaultIfEmpty()
                join c in _context.Clinics.AsNoTracking() on d.ClinicId equals c.Id into cj
                from c in cj.DefaultIfEmpty()
                select new { d, u, s, c };

            if (filter != null)
            {
                if (filter.SpecializationId != null)
                    query = query.Where(x => x.d.SpecializationId == filter.SpecializationId);
                if (filter.ClinicId != null)
                    query = query.Where(x => x.d.ClinicId == filter.ClinicId);
                if (filter.IsVerified != null)
                    query = query.Where(x => x.d.IsVerified == filter.IsVerified);
                if (filter.IsAvailableOnline != null)
                    query = query.Where(x => x.d.IsAvailableOnline == filter.IsAvailableOnline);
                if (filter.Rating != null)
                    query = query.Where(x => x.d.Rating >= filter.Rating);
                if (filter.ExperienceYears != null)
                    query = query.Where(x => x.d.ExperienceYears >= filter.ExperienceYears);
                if (!string.IsNullOrWhiteSpace(filter.Education))
                    query = query.Where(x => x.d.Education.Contains(filter.Education));
            }

            var totalCountInMemory = query.Count();
            var itemsInMemory = query
                .OrderByDescending(x => x.d.Rating)
                .Skip((pageInMemory - 1) * pageSizeInMemory)
                .Take(pageSizeInMemory)
                .Select(x => new DoctorDto
                {
                    Id = x.d.Id,
                    UserId = x.d.UserId,
                    SpecializationId = x.d.SpecializationId,
                    ClinicId = x.d.ClinicId,
                    ConsultationPrice = x.d.ConsultationPrice,
                    IsAvailableOnline = x.d.IsAvailableOnline,
                    IsVerified = x.d.IsVerified,
                    Rating = x.d.Rating,
                    TotalReviews = x.d.TotalReviews,
                    TotalConsultations = x.d.TotalConsultations,
                    FirstName = x.u.FirstName,
                    LastName = x.u.LastName,
                    MiddleName = x.u.MiddleName,
                    PhoneNumber = x.u.PhoneNumber,
                    Email = x.u.Email,
                    AvatarUrl = x.u.AvatarUrl,
                    Language = x.u.Language,
                    SpecializationNameRus = x.s != null ? x.s.NameRus : null,
                    ClinicName = x.c != null ? x.c.Name : null,
                    ClinicCity = x.c != null ? x.c.City : null
                })
                .ToList();

            var totalPagesInMemory = (int)Math.Ceiling(totalCountInMemory / (double)pageSizeInMemory);
            return new PagedResult<DoctorDto>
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
        sb.Append("""
select d."Id", d."UserId", d."SpecializationId", d."ClinicId", d."ConsultationPrice", d."IsAvailableOnline", d."IsVerified",
       d."Rating", d."TotalReviews", d."TotalConsultations",
       u."FirstName", u."LastName", u."MiddleName", u."PhoneNumber", u."Email", u."AvatarUrl", u."Language",
       s."NameRus" as "SpecializationNameRus",
       c."Name" as "ClinicName", c."City" as "ClinicCity"
from "Doctors" d
join "AspNetUsers" u on u."Id" = d."UserId"
left join "Specializations" s on s."Id" = d."SpecializationId"
left join "Clinics" c on c."Id" = d."ClinicId"
where 1=1
""");

        var parameters = new DynamicParameters();
        if (filter != null)
        {
            if (filter.SpecializationId != null)
            {
                sb.Append(" and d.\"SpecializationId\" = @SpecializationId");
                parameters.Add("SpecializationId", filter.SpecializationId);
            }
            if (filter.ClinicId != null)
            {
                sb.Append(" and d.\"ClinicId\" = @ClinicId");
                parameters.Add("ClinicId", filter.ClinicId);
            }
            if (filter.IsVerified != null)
            {
                sb.Append(" and d.\"IsVerified\" = @IsVerified");
                parameters.Add("IsVerified", filter.IsVerified);
            }
            if (filter.IsAvailableOnline != null)
            {
                sb.Append(" and d.\"IsAvailableOnline\" = @IsAvailableOnline");
                parameters.Add("IsAvailableOnline", filter.IsAvailableOnline);
            }
            if (filter.Rating != null)
            {
                sb.Append(" and d.\"Rating\" >= @Rating");
                parameters.Add("Rating", filter.Rating);
            }
            if (filter.ExperienceYears != null)
            {
                sb.Append(" and d.\"ExperienceYears\" >= @ExperienceYears");
                parameters.Add("ExperienceYears", filter.ExperienceYears);
            }
            if (!string.IsNullOrWhiteSpace(filter.Education))
            {
                sb.Append(" and d.\"Education\" ILIKE @Education");
                parameters.Add("Education", $"%{filter.Education}%");
            }
        }

        var countSql = "select count(*) from (" + sb.ToString() + ") q";
        var conn = _context.Database.GetDbConnection();
        var totalCount = await conn.ExecuteScalarAsync<int>(countSql, parameters);

        sb.Append(" order by d.\"Rating\" desc");
        sb.Append(" limit @Take offset @Skip");
        parameters.Add("Take", pageSize);
        parameters.Add("Skip", (page - 1) * pageSize);

        var items = (await conn.QueryAsync<DoctorDto>(sb.ToString(), parameters)).ToList();

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        return new PagedResult<DoctorDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<List<Doctor>> GetByClinicIdAsync(int clinicId)
    {
        return await _context.Doctors.AsNoTracking().Where(x => x.ClinicId == clinicId).ToListAsync();
    }

    public async Task<List<Doctor>> GetBySpecializationAsync(int specializationId)
    {
        return await _context.Doctors.AsNoTracking().Where(x => x.SpecializationId == specializationId).ToListAsync();
    }

    public async Task CreateAsync(Doctor doctor)
    {
        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Doctor doctor)
    {
        _context.Doctors.Update(doctor);
        await _context.SaveChangesAsync();
    }

    public async Task VerifyAsync(int doctorId)
    {
        if (IsInMemory())
        {
            var doctor = await _context.Doctors.FirstOrDefaultAsync(x => x.Id == doctorId);
            if (doctor != null)
            {
                doctor.IsVerified = true;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Doctors.Where(x => x.Id == doctorId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsVerified, true));
    }

    public async Task UpdateRatingAsync(int id, decimal rating, int total)
    {
        if (IsInMemory())
        {
            var doctor = await _context.Doctors.FirstOrDefaultAsync(x => x.Id == id);
            if (doctor != null)
            {
                doctor.Rating = rating;
                doctor.TotalReviews = total;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Doctors.Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Rating, rating)
                .SetProperty(x => x.TotalReviews, total));
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Doctors.FindAsync(id);
        if (entity != null)
        {
            _context.Doctors.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Doctor>> GetAllAsync()
    {
        return await _context.Doctors.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Doctors.AnyAsync(x => x.Id == id);
    }
}
