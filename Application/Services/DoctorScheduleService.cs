using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class DoctorScheduleService(IMapper mapper,IDoctorScheduleRepository repository,ILogger<DoctorScheduleService> logger,IMemoryCache cache) : IDoctorScheduleService
{
    private readonly IDoctorScheduleRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<DoctorScheduleService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"DoctorScheduleService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<List<GetDoctorScheduleDto>> GetByDoctorIdAsync(int doctorId)
    {
        var cacheKey = BuildCacheKey("GetByDoctorIdAsync", doctorId);
        if (_cache.TryGetValue(cacheKey, out List<GetDoctorScheduleDto> cached))
            return cached;
        var result = await _repository.GetByDoctorIdAsync(doctorId);
        var mapped = _mapper.Map<List<GetDoctorScheduleDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<Response<GetDoctorScheduleDto>> GetByDoctorAndDayAsync(int doctorId, DayOfWeek day)
    {
        var cacheKey = BuildCacheKey("GetByDoctorAndDayAsync", doctorId, day);
        if (_cache.TryGetValue(cacheKey, out Response<GetDoctorScheduleDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByDoctorAndDayAsync(doctorId, day);
            if (result == null)
            {
                var notFound = new Response<GetDoctorScheduleDto>(HttpStatusCode.NotFound, "DoctorSchedule not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetDoctorScheduleDto>(result);
            var ok = new Response<GetDoctorScheduleDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetDoctorScheduleDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpsertAsync(DoctorSchedule schedule)
    {
        try
        {
            await _repository.UpsertAsync(schedule);
            return new Response<string>(HttpStatusCode.OK, "DoctorSchedule UpsertAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        try
        {
            await _repository.DeleteAsync(id);
            return new Response<string>(HttpStatusCode.OK, "DoctorSchedule DeleteAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> ActivateAsync(int id)
    {
        try
        {
            await _repository.ActivateAsync(id);
            return new Response<string>(HttpStatusCode.OK, "DoctorSchedule activated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeactivateAsync(int id)
    {
        try
        {
            await _repository.DeactivateAsync(id);
            return new Response<string>(HttpStatusCode.OK, "DoctorSchedule deactivated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetDoctorScheduleDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetDoctorScheduleDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var mapped = _mapper.Map<List<GetDoctorScheduleDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}