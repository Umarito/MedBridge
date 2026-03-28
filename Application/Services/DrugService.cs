using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class DrugService(IMapper mapper,IDrugRepository repository,ILogger<DrugService> logger,IMemoryCache cache) : IDrugService
{
    private readonly IDrugRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<DrugService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"DrugService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<Response<GetDrugDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetDrugDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetDrugDto>(HttpStatusCode.NotFound, "Drug not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetDrugDto>(result);
            var ok = new Response<GetDrugDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetDrugDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<IEnumerable<GetDrugDto>> SearchAsync(string query, DrugCategory? category)
    {
        var cacheKey = BuildCacheKey("SearchAsync", query, category);
        if (_cache.TryGetValue(cacheKey, out List<GetDrugDto> cached))
            return cached;
        var result = await _repository.SearchAsync(query, category);
        var mapped = _mapper.Map<List<GetDrugDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<List<GetDrugDto>> GetByNameAsync(string name)
    {
        var cacheKey = BuildCacheKey("GetByNameAsync", name);
        if (_cache.TryGetValue(cacheKey, out List<GetDrugDto> cached))
            return cached;
        var result = await _repository.GetByNameAsync(name);
        var mapped = _mapper.Map<List<GetDrugDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<Response<string>> CreateAsync(InsertDrugDto dto)
    {
        try
        {
            var entity = _mapper.Map<Drug>(dto);
            await _repository.CreateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Drug created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(UpdateDrugDto dto)
    {
        try
        {
            var entity = _mapper.Map<Drug>(dto);
            await _repository.UpdateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Drug updated successfully");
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
            return new Response<string>(HttpStatusCode.OK, "Drug deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetDrugDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetDrugDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var mapped = _mapper.Map<List<GetDrugDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}
