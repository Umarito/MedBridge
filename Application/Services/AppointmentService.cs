using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class AppointmentService(IMapper mapper,IAppointmentRepository repository,ILogger<AppointmentService> logger,IMemoryCache cache) : IAppointmentService
{
    private readonly IAppointmentRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<AppointmentService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"AppointmentService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<Response<GetAppointmentDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetAppointmentDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetAppointmentDto>(HttpStatusCode.NotFound, "Appointment not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetAppointmentDto>(result);
            var ok = new Response<GetAppointmentDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetAppointmentDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<AppointmentDetailsDto>> GetWithDetailsAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetWithDetailsAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<AppointmentDetailsDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetWithDetailsAsync(id);
            if (result == null)
            {
                var notFound = new Response<AppointmentDetailsDto>(HttpStatusCode.NotFound, "Appointment not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var ok = new Response<AppointmentDetailsDto>(HttpStatusCode.OK, "OK", result);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<AppointmentDetailsDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<PagedResult<GetAppointmentDto>> GetByPatientAsync(int patientId, AppointmentStatus? status, int page, int size)
    {
        var cacheKey = BuildCacheKey("GetByPatientAsync", patientId, status, page, size);
        if (_cache.TryGetValue(cacheKey, out PagedResult<GetAppointmentDto> cached))
            return cached;
        var result = await _repository.GetByPatientAsync(patientId, status, page, size);
        var mapped = _mapper.Map<PagedResult<GetAppointmentDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<List<GetAppointmentDto>> GetByDoctorAsync(int doctorId, DateTime date)
    {
        var cacheKey = BuildCacheKey("GetByDoctorAsync", doctorId, date);
        if (_cache.TryGetValue(cacheKey, out List<GetAppointmentDto> cached))
            return cached;
        var result = await _repository.GetByDoctorAsync(doctorId, date);
        var mapped = _mapper.Map<List<GetAppointmentDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<List<GetAppointmentDto>> GetUpcomingByPatientAsync(int patientId)
    {
        var cacheKey = BuildCacheKey("GetUpcomingByPatientAsync", patientId);
        if (_cache.TryGetValue(cacheKey, out List<GetAppointmentDto> cached))
            return cached;
        var result = await _repository.GetUpcomingByPatientAsync(patientId);
        var mapped = _mapper.Map<List<GetAppointmentDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<Response<string>> CreateAsync(InsertAppointmentDto dto)
    {
        try
        {
            var entity = _mapper.Map<Appointment>(dto);
            await _repository.CreateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Appointment created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateStatusAsync(int id, AppointmentStatus status)
    {
        try
        {
            await _repository.UpdateStatusAsync(id, status);
            return new Response<string>(HttpStatusCode.OK, "Appointment UpdateStatusAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> CancelAsync(int id, string reason)
    {
        try
        {
            await _repository.CancelAsync(id, reason);
            return new Response<string>(HttpStatusCode.OK, "Appointment CancelAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<bool> HasConflictAsync(int doctorId, DateTime scheduledAt)
    {
        return await _repository.HasConflictAsync(doctorId, scheduledAt);
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        try
        {
            await _repository.DeleteAsync(id);
            return new Response<string>(HttpStatusCode.OK, "Appointment deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(UpdateAppointmentDto dto)
    {
        try
        {
            var entity = _mapper.Map<Appointment>(dto);
            await _repository.UpdateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Appointment updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetAppointmentDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetAppointmentDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var mapped = _mapper.Map<List<GetAppointmentDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}