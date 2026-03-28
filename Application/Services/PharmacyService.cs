using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class PharmacyService(IMapper mapper,IPharmacyRepository repository,ILogger<PharmacyService> logger,IMemoryCache cache) : IPharmacyService
{
    private readonly IPharmacyRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<PharmacyService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"PharmacyService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<Response<GetPharmacyDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetPharmacyDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetPharmacyDto>(HttpStatusCode.NotFound, "Pharmacy not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetPharmacyDto>(result);
            var ok = new Response<GetPharmacyDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetPharmacyDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetPharmacyDto>> GetByCityAsync(string city)
    {
        var cacheKey = BuildCacheKey("GetByCityAsync", city);
        if (_cache.TryGetValue(cacheKey, out List<GetPharmacyDto> cached))
            return cached;
        var result = await _repository.GetByCityAsync(city);
        var mapped = _mapper.Map<List<GetPharmacyDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<List<GetPharmacyDto>> GetNearbyAsync(decimal lat, decimal lon, decimal radiusKm)
    {
        var cacheKey = BuildCacheKey("GetNearbyAsync", lat, lon, radiusKm);
        if (_cache.TryGetValue(cacheKey, out List<GetPharmacyDto> cached))
            return cached;
        var result = await _repository.GetNearbyAsync(lat, lon, radiusKm);
        var mapped = _mapper.Map<List<GetPharmacyDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<Response<string>> CreateAsync(InsertPharmacyDto dto)
    {
        try
        {
            var entity = _mapper.Map<Pharmacy>(dto);
            await _repository.CreateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Pharmacy created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(UpdatePharmacyDto dto)
    {
        try
        {
            var entity = _mapper.Map<Pharmacy>(dto);
            await _repository.UpdateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Pharmacy updated successfully");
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
            return new Response<string>(HttpStatusCode.OK, "Pharmacy deleted successfully");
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
            return new Response<string>(HttpStatusCode.OK, "Pharmacy activated successfully");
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
            return new Response<string>(HttpStatusCode.OK, "Pharmacy deactivated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetPharmacyDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetPharmacyDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var mapped = _mapper.Map<List<GetPharmacyDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}