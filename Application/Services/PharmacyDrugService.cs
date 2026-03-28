using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class PharmacyDrugService(IMapper mapper,IPharmacyDrugRepository repository,ILogger<PharmacyDrugService> logger,IMemoryCache cache) : IPharmacyDrugService
{
    private readonly IPharmacyDrugRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<PharmacyDrugService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"PharmacyDrugService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<List<PharmacyDrugDto>> GetAvailableByDrugAsync(int drugId)
    {
        var cacheKey = BuildCacheKey("GetAvailableByDrugAsync", drugId);
        if (_cache.TryGetValue(cacheKey, out List<PharmacyDrugDto> cached))
            return cached;
        var result = await _repository.GetAvailableByDrugAsync(drugId);
        _cache.Set(cacheKey, result, CacheOptions());
        return result;
    }

    public async Task<List<PharmacyDrugDto>> GetAvailableInCityAsync(int drugId, string city)
    {
        var cacheKey = BuildCacheKey("GetAvailableInCityAsync", drugId, city);
        if (_cache.TryGetValue(cacheKey, out List<PharmacyDrugDto> cached))
            return cached;
        var result = await _repository.GetAvailableInCityAsync(drugId, city);
        _cache.Set(cacheKey, result, CacheOptions());
        return result;
    }

    public async Task<List<GetPharmacyDrugDto>> GetByPharmacyIdAsync(int pharmacyId)
    {
        var cacheKey = BuildCacheKey("GetByPharmacyIdAsync", pharmacyId);
        if (_cache.TryGetValue(cacheKey, out List<GetPharmacyDrugDto> cached))
            return cached;
        var result = await _repository.GetByPharmacyIdAsync(pharmacyId);
        var mapped = _mapper.Map<List<GetPharmacyDrugDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<Response<string>> UpdateAvailabilityAsync(int pharmacyId, int drugId, bool isAvailable, decimal price)
    {
        try
        {
            await _repository.UpdateAvailabilityAsync(pharmacyId, drugId, isAvailable, price);
            return new Response<string>(HttpStatusCode.OK, "PharmacyDrug UpdateAvailabilityAsync successfully");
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
            return new Response<string>(HttpStatusCode.OK, "PharmacyDrug deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<GetPharmacyDrugDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetPharmacyDrugDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetPharmacyDrugDto>(HttpStatusCode.NotFound, "PharmacyDrug not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetPharmacyDrugDto>(result);
            var ok = new Response<GetPharmacyDrugDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetPharmacyDrugDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> ActivateAsync(int id)
    {
        try
        {
            await _repository.ActivateAsync(id);
            return new Response<string>(HttpStatusCode.OK, "PharmacyDrug activated successfully");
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
            return new Response<string>(HttpStatusCode.OK, "PharmacyDrug deactivated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetPharmacyDrugDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetPharmacyDrugDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var dto = _mapper.Map<List<GetPharmacyDrugDto>>(result);
        _cache.Set(cacheKey, dto, CacheOptions());
        return dto;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}
