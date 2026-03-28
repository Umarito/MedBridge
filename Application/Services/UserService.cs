using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class UserService(IMapper mapper,IUserRepository repository,ILogger<UserService> logger,IMemoryCache cache) : IUserService
{
    private readonly IUserRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<UserService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"UserService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<Response<GetUserDto>> GetByIdAsync(string id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetUserDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetUserDto>(HttpStatusCode.NotFound, "User not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetUserDto>(result);
            var ok = new Response<GetUserDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetUserDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<GetUserDto>> GetByPhoneAsync(string phone)
    {
        var cacheKey = BuildCacheKey("GetByPhoneAsync", phone);
        if (_cache.TryGetValue(cacheKey, out Response<GetUserDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByPhoneAsync(phone);
            if (result == null)
            {
                var notFound = new Response<GetUserDto>(HttpStatusCode.NotFound, "User not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetUserDto>(result);
            var ok = new Response<GetUserDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetUserDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<GetUserDto>> GetByEmailAsync(string email)
    {
        var cacheKey = BuildCacheKey("GetByEmailAsync", email);
        if (_cache.TryGetValue(cacheKey, out Response<GetUserDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByEmailAsync(email);
            if (result == null)
            {
                var notFound = new Response<GetUserDto>(HttpStatusCode.NotFound, "User not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetUserDto>(result);
            var ok = new Response<GetUserDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetUserDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> CreateAsync(InsertUserDto dto)
    {
        try
        {
            var entity = _mapper.Map<ApplicationUser>(dto);
            await _repository.CreateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "User created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(UpdateUserDto dto)
    {
        try
        {
            var entity = _mapper.Map<ApplicationUser>(dto);
            await _repository.UpdateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "User updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeactivateAsync(string id)
    {
        try
        {
            await _repository.DeactivateAsync(id);
            return new Response<string>(HttpStatusCode.OK, "User DeactivateAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<bool> ExistsByPhoneAsync(string phone)
    {
        return await _repository.ExistsByPhoneAsync(phone);
    }

    public async Task<Response<string>> ChangePasswordAsync(string id, string newHash)
    {
        try
        {
            await _repository.ChangePasswordAsync(id, newHash);
            return new Response<string>(HttpStatusCode.OK, "User ChangePasswordAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> AddAsync(InsertUserDto dto)
    {
        try
        {
            var entity = _mapper.Map<ApplicationUser>(dto);
            await _repository.AddAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "User created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(string userId)
    {
        try
        {
            await _repository.DeleteAsync(userId);
            return new Response<string>(HttpStatusCode.OK, "User DeleteAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<PagedResult<GetUserDto>> GetAllUsersAsync(UserFilter filter, PagedQuery pagedQuery, CancellationToken ct)
    {
        var cacheKey = BuildCacheKey("GetAllUsersAsync", filter, pagedQuery, ct);
        if (_cache.TryGetValue(cacheKey, out PagedResult<GetUserDto> cached))
            return cached;
        var result = await _repository.GetAllUsersAsync(filter, pagedQuery, ct);
        var mapped = _mapper.Map<PagedResult<GetUserDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<List<GetUserDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetUserDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var mapped = _mapper.Map<List<GetUserDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<bool> ExistsAsync(string id)
    {
        return await _repository.ExistsAsync(id);
    }
}