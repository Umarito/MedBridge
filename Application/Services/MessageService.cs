using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class MessageService(IMapper mapper,IMessageRepository repository,ILogger<MessageService> logger,IMemoryCache cache) : IMessageService
{
    private readonly IMessageRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<MessageService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"MessageService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<PagedResult<GetMessageDto>> GetByConsultationIdAsync(int consultationId, int page, int size)
    {
        var cacheKey = BuildCacheKey("GetByConsultationIdAsync", consultationId, page, size);
        if (_cache.TryGetValue(cacheKey, out PagedResult<GetMessageDto> cached))
            return cached;
        var result = await _repository.GetByConsultationIdAsync(consultationId, page, size);
        var mapped = _mapper.Map<PagedResult<GetMessageDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<List<GetMessageDto>> GetLatestAsync(int consultationId, int count)
    {
        var cacheKey = BuildCacheKey("GetLatestAsync", consultationId, count);
        if (_cache.TryGetValue(cacheKey, out List<GetMessageDto> cached))
            return cached;
        var result = await _repository.GetLatestAsync(consultationId, count);
        var mapped = _mapper.Map<List<GetMessageDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<Response<string>> CreateAsync(InsertMessageDto dto)
    {
        try
        {
            var entity = _mapper.Map<Message>(dto);
            await _repository.CreateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Message created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> MarkAsReadAsync(int consultationId, string readerId)
    {
        try
        {
            await _repository.MarkAsReadAsync(consultationId, readerId);
            return new Response<string>(HttpStatusCode.OK, "Message MarkAsReadAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<int> GetUnreadCountAsync(int consultationId, string userId)
    {
        return await _repository.GetUnreadCountAsync(consultationId, userId);
    }

    public async Task<Response<GetMessageDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetMessageDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetMessageDto>(HttpStatusCode.NotFound, "Message not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetMessageDto>(result);
            var ok = new Response<GetMessageDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetMessageDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        try
        {
            await _repository.DeleteAsync(id);
            return new Response<string>(HttpStatusCode.OK, "Message deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(UpdateMessageDto dto)
    {
        try
        {
            var entity = _mapper.Map<Message>(dto);
            await _repository.UpdateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Message updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetMessageDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetMessageDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var dto = _mapper.Map<List<GetMessageDto>>(result);
        _cache.Set(cacheKey, dto, CacheOptions());
        return dto;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}
