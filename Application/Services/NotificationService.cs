using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class NotificationService(IMapper mapper,INotificationRepository repository,ILogger<NotificationService> logger,IMemoryCache cache) : INotificationService
{
    private readonly INotificationRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<NotificationService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"NotificationService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<PagedResult<GetNotificationDto>> GetByUserAsync(string userId, int page, int size)
    {
        var cacheKey = BuildCacheKey("GetByUserAsync", userId, page, size);
        if (_cache.TryGetValue(cacheKey, out PagedResult<GetNotificationDto> cached))
            return cached;
        var result = await _repository.GetByUserAsync(userId, page, size);
        var mapped = _mapper.Map<PagedResult<GetNotificationDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<int> GetUnreadCountAsync(string userId)
    {
        return await _repository.GetUnreadCountAsync(userId);
    }

    public async Task<Response<string>> CreateAsync(InsertNotificationDto dto)
    {
        try
        {
            var entity = _mapper.Map<Notification>(dto);
            await _repository.CreateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Notification created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> CreateRangeAsync(IEnumerable<Notification> items)
    {
        try
        {
            await _repository.CreateRangeAsync(items);
            return new Response<string>(HttpStatusCode.OK, "Notification CreateRangeAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> MarkAsReadAsync(int id)
    {
        try
        {
            await _repository.MarkAsReadAsync(id);
            return new Response<string>(HttpStatusCode.OK, "Notification MarkAsReadAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> MarkAllAsReadAsync(string userId)
    {
        try
        {
            await _repository.MarkAllAsReadAsync(userId);
            return new Response<string>(HttpStatusCode.OK, "Notification MarkAllAsReadAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<GetNotificationDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetNotificationDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetNotificationDto>(HttpStatusCode.NotFound, "Notification not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetNotificationDto>(result);
            var ok = new Response<GetNotificationDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetNotificationDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        try
        {
            await _repository.DeleteAsync(id);
            return new Response<string>(HttpStatusCode.OK, "Notification deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(UpdateNotificationDto dto)
    {
        try
        {
            var entity = _mapper.Map<Notification>(dto);
            await _repository.UpdateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Notification updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<IEnumerable<GetNotificationDto>>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out Response<IEnumerable<GetNotificationDto>> cached))
            return cached;
        try
        {
            var result = await _repository.GetAllAsync();
            var dto = _mapper.Map<List<GetNotificationDto>>(result);
            var ok = new Response<IEnumerable<GetNotificationDto>>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<IEnumerable<GetNotificationDto>>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<bool>> ExistsAsync(int id)
    {
        var cacheKey = BuildCacheKey("ExistsAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<bool> cached))
            return cached;
        try
        {
            var result = await _repository.ExistsAsync(id);
            var ok = new Response<bool>(HttpStatusCode.OK, "OK", result);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<bool>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
}