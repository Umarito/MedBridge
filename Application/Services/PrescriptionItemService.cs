using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class PrescriptionItemService(IMapper mapper,IPrescriptionItemRepository repository,ILogger<PrescriptionItemService> logger,IMemoryCache cache) : IPrescriptionItemService
{
    private readonly IPrescriptionItemRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<PrescriptionItemService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"PrescriptionItemService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<List<GetPrescriptionItemDto>> GetByPrescriptionIdAsync(int prescriptionId)
    {
        var cacheKey = BuildCacheKey("GetByPrescriptionIdAsync", prescriptionId);
        if (_cache.TryGetValue(cacheKey, out List<GetPrescriptionItemDto> cached))
            return cached;
        var result = await _repository.GetByPrescriptionIdAsync(prescriptionId);
        var mapped = _mapper.Map<List<GetPrescriptionItemDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<Response<string>> CreateRangeAsync(IEnumerable<PrescriptionItem> items)
    {
        try
        {
            await _repository.CreateRangeAsync(items);
            return new Response<string>(HttpStatusCode.OK, "PrescriptionItem CreateRangeAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<GetPrescriptionItemDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetPrescriptionItemDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetPrescriptionItemDto>(HttpStatusCode.NotFound, "PrescriptionItem not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetPrescriptionItemDto>(result);
            var ok = new Response<GetPrescriptionItemDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetPrescriptionItemDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        try
        {
            await _repository.DeleteAsync(id);
            return new Response<string>(HttpStatusCode.OK, "PrescriptionItem deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(UpdatePrescriptionItemDto dto)
    {
        try
        {
            var entity = _mapper.Map<PrescriptionItem>(dto);
            await _repository.UpdateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "PrescriptionItem updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetPrescriptionItemDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetPrescriptionItemDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var dto = _mapper.Map<List<GetPrescriptionItemDto>>(result);
        _cache.Set(cacheKey, dto, CacheOptions());
        return dto;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}
