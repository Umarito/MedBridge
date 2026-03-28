using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class ClinicService(IMapper mapper,IClinicRepository repository,ILogger<ClinicService> logger,IMemoryCache cache) : IClinicService
{
    private readonly IClinicRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<ClinicService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
    private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"ClinicService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<Response<GetClinicDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetClinicDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetClinicDto>(HttpStatusCode.NotFound, "Clinic not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetClinicDto>(result);
            var ok = new Response<GetClinicDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetClinicDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<PagedResult<GetClinicDto>> GetPagedAsync(ClinicFilter filter, PagedQuery pagedQuery)
    {
        var cacheKey = BuildCacheKey("GetPagedAsync", filter, pagedQuery);
        if (_cache.TryGetValue(cacheKey, out PagedResult<GetClinicDto> cached))
            return cached;
        var result = await _repository.GetPagedAsync(filter, pagedQuery);
        var mapped = _mapper.Map<PagedResult<GetClinicDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<List<GetClinicDto>> GetByCityAsync(string city)
    {
        var cacheKey = BuildCacheKey("GetByCityAsync", city);
        if (_cache.TryGetValue(cacheKey, out List<GetClinicDto> cached))
            return cached;
        var result = await _repository.GetByCityAsync(city);
        var mapped = _mapper.Map<List<GetClinicDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<Response<string>> CreateAsync(InsertClinicDto dto)
    {
        try
        {
            var entity = _mapper.Map<Clinic>(dto);
            await _repository.CreateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Clinic created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(UpdateClinicDto dto)
    {
        try
        {
            var entity = _mapper.Map<Clinic>(dto);
            await _repository.UpdateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Clinic updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> VerifyAsync(int id)
    {
        try
        {
            await _repository.VerifyAsync(id);
            return new Response<string>(HttpStatusCode.OK, "Clinic VerifyAsync successfully");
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
            return new Response<string>(HttpStatusCode.OK, "Clinic DeactivateAsync successfully");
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
            return new Response<string>(HttpStatusCode.OK, "Clinic activated successfully");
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
            return new Response<string>(HttpStatusCode.OK, "Clinic deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetClinicDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetClinicDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var mapped = _mapper.Map<List<GetClinicDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}