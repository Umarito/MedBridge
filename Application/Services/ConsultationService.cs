using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class ConsultationService(IMapper mapper,IConsultationRepository repository,ILogger<ConsultationService> logger,IMemoryCache cache) : IConsultationService
{
    private readonly IConsultationRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<ConsultationService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"ConsultationService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<Response<GetConsultationDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetConsultationDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetConsultationDto>(HttpStatusCode.NotFound, "Consultation not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetConsultationDto>(result);
            var ok = new Response<GetConsultationDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetConsultationDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<GetConsultationDto>> GetByAppointmentIdAsync(int appointmentId)
    {
        var cacheKey = BuildCacheKey("GetByAppointmentIdAsync", appointmentId);
        if (_cache.TryGetValue(cacheKey, out Response<GetConsultationDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByAppointmentIdAsync(appointmentId);
            if (result == null)
            {
                var notFound = new Response<GetConsultationDto>(HttpStatusCode.NotFound, "Consultation not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetConsultationDto>(result);
            var ok = new Response<GetConsultationDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetConsultationDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<ConsultationWithMessagesDto>> GetWithMessagesAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetWithMessagesAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<ConsultationWithMessagesDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetWithMessagesAsync(id);
            if (result == null)
            {
                var notFound = new Response<ConsultationWithMessagesDto>(HttpStatusCode.NotFound, "Consultation not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var ok = new Response<ConsultationWithMessagesDto>(HttpStatusCode.OK, "OK", result);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<ConsultationWithMessagesDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<PagedResult<ConsultationDto>> GetHistoryByPatientAsync(int patientId, int page, int size)
    {
        var cacheKey = BuildCacheKey("GetHistoryByPatientAsync", patientId, page, size);
        if (_cache.TryGetValue(cacheKey, out PagedResult<ConsultationDto> cached))
            return cached;
        var result = await _repository.GetHistoryByPatientAsync(patientId, page, size);
        _cache.Set(cacheKey, result, CacheOptions());
        return result;
    }

    public async Task<PagedResult<ConsultationDto>> GetHistoryByDoctorAsync(int doctorId, int page, int size)
    {
        var cacheKey = BuildCacheKey("GetHistoryByDoctorAsync", doctorId, page, size);
        if (_cache.TryGetValue(cacheKey, out PagedResult<ConsultationDto> cached))
            return cached;
        var result = await _repository.GetHistoryByDoctorAsync(doctorId, page, size);
        _cache.Set(cacheKey, result, CacheOptions());
        return result;
    }

    public async Task<Response<string>> CreateAsync(InsertConsultationDto dto)
    {
        try
        {
            var entity = _mapper.Map<Consultation>(dto);
            await _repository.CreateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Consultation created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> StartAsync(int id)
    {
        try
        {
            await _repository.StartAsync(id);
            return new Response<string>(HttpStatusCode.OK, "Consultation StartAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> EndAsync(int id)
    {
        try
        {
            await _repository.EndAsync(id);
            return new Response<string>(HttpStatusCode.OK, "Consultation EndAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateNotesAsync(int id, string notes, string? diagnosis, string? recommendations)
    {
        try
        {
            await _repository.UpdateNotesAsync(id, notes, diagnosis, recommendations);
            return new Response<string>(HttpStatusCode.OK, "Consultation UpdateNotesAsync successfully");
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
            return new Response<string>(HttpStatusCode.OK, "Consultation deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(UpdateConsultationDto dto)
    {
        try
        {
            var entity = _mapper.Map<Consultation>(dto);
            await _repository.UpdateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Consultation updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetConsultationDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetConsultationDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var dto = _mapper.Map<List<GetConsultationDto>>(result);
        _cache.Set(cacheKey, dto, CacheOptions());
        return dto;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}
