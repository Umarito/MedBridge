using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class PrescriptionService(IMapper mapper,IPrescriptionRepository repository,ILogger<PrescriptionService> logger,IMemoryCache cache) : IPrescriptionService
{
    private readonly IPrescriptionRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<PrescriptionService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"PrescriptionService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<Response<GetPrescriptionDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetPrescriptionDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetPrescriptionDto>(HttpStatusCode.NotFound, "Prescription not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetPrescriptionDto>(result);
            var ok = new Response<GetPrescriptionDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetPrescriptionDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<PrescriptionDto>> GetWithItemsAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetWithItemsAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<PrescriptionDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetWithItemsAsync(id);
            if (result == null)
            {
                var notFound = new Response<PrescriptionDto>(HttpStatusCode.NotFound, "Prescription not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var ok = new Response<PrescriptionDto>(HttpStatusCode.OK, "OK", result);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<PrescriptionDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetPrescriptionDto>> GetByPatientAsync(int patientId)
    {
        var cacheKey = BuildCacheKey("GetByPatientAsync", patientId);
        if (_cache.TryGetValue(cacheKey, out List<GetPrescriptionDto> cached))
            return cached;
        var result = await _repository.GetByPatientAsync(patientId);
        var mapped = _mapper.Map<List<GetPrescriptionDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<List<GetPrescriptionDto>> GetActiveByPatientAsync(int patientId)
    {
        var cacheKey = BuildCacheKey("GetActiveByPatientAsync", patientId);
        if (_cache.TryGetValue(cacheKey, out List<GetPrescriptionDto> cached))
            return cached;
        var result = await _repository.GetActiveByPatientAsync(patientId);
        var mapped = _mapper.Map<List<GetPrescriptionDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<Response<GetPrescriptionDto>> GetByConsultationAsync(int consultationId)
    {
        var cacheKey = BuildCacheKey("GetByConsultationAsync", consultationId);
        if (_cache.TryGetValue(cacheKey, out Response<GetPrescriptionDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByConsultationAsync(consultationId);
            if (result == null)
            {
                var notFound = new Response<GetPrescriptionDto>(HttpStatusCode.NotFound, "Prescription not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetPrescriptionDto>(result);
            var ok = new Response<GetPrescriptionDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetPrescriptionDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> CreateWithItemsAsync(Prescription prescription, List<PrescriptionItem> items)
    {
        try
        {
            await _repository.CreateWithItemsAsync(prescription, items);
            return new Response<string>(HttpStatusCode.OK, "Prescription CreateWithItemsAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateStatusAsync(int id, PrescriptionStatus status)
    {
        try
        {
            await _repository.UpdateStatusAsync(id, status);
            return new Response<string>(HttpStatusCode.OK, "Prescription UpdateStatusAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> AddAsync(InsertPrescriptionDto dto)
    {
        try
        {
            var entity = _mapper.Map<Prescription>(dto);
            await _repository.AddAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Prescription added successfully");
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
            return new Response<string>(HttpStatusCode.OK, "Prescription deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(UpdatePrescriptionDto dto)
    {
        try
        {
            var entity = _mapper.Map<Prescription>(dto);
            await _repository.UpdateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Prescription updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetPrescriptionDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetPrescriptionDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var dto = _mapper.Map<List<GetPrescriptionDto>>(result);
        _cache.Set(cacheKey, dto, CacheOptions());
        return dto;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}
