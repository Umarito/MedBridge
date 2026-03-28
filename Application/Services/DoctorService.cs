using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class DoctorService(IMapper mapper,IDoctorRepository repository,ILogger<DoctorService> logger,IMemoryCache cache) : IDoctorService
{
    private readonly IDoctorRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<DoctorService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"DoctorService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<Response<GetDoctorDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetDoctorDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetDoctorDto>(HttpStatusCode.NotFound, "Doctor not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetDoctorDto>(result);
            var ok = new Response<GetDoctorDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetDoctorDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<DoctorDetailsDto>> GetWithDetailsAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetWithDetailsAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<DoctorDetailsDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetWithDetailsAsync(id);
            if (result == null)
            {
                var notFound = new Response<DoctorDetailsDto>(HttpStatusCode.NotFound, "Doctor not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var ok = new Response<DoctorDetailsDto>(HttpStatusCode.OK, "OK", result);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<DoctorDetailsDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<PagedResult<DoctorDto>> GetPagedAsync(DoctorFilter filter, PagedQuery pagedQuery)
    {
        var cacheKey = BuildCacheKey("GetPagedAsync", filter, pagedQuery);
        if (_cache.TryGetValue(cacheKey, out PagedResult<DoctorDto> cached))
            return cached;
        var result = await _repository.GetPagedAsync(filter, pagedQuery);
        _cache.Set(cacheKey, result, CacheOptions());
        return result;
    }

    public async Task<List<GetDoctorDto>> GetByClinicIdAsync(int clinicId)
    {
        var cacheKey = BuildCacheKey("GetByClinicIdAsync", clinicId);
        if (_cache.TryGetValue(cacheKey, out List<GetDoctorDto> cached))
            return cached;
        var result = await _repository.GetByClinicIdAsync(clinicId);
        var mapped = _mapper.Map<List<GetDoctorDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<List<GetDoctorDto>> GetBySpecializationAsync(int specializationId)
    {
        var cacheKey = BuildCacheKey("GetBySpecializationAsync", specializationId);
        if (_cache.TryGetValue(cacheKey, out List<GetDoctorDto> cached))
            return cached;
        var result = await _repository.GetBySpecializationAsync(specializationId);
        var mapped = _mapper.Map<List<GetDoctorDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<Response<string>> CreateAsync(InsertDoctorDto dto)
    {
        try
        {
            var entity = _mapper.Map<Doctor>(dto);
            await _repository.CreateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Doctor created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(UpdateDoctorDto dto)
    {
        try
        {
            var entity = _mapper.Map<Doctor>(dto);
            await _repository.UpdateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Doctor updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> VerifyAsync(int doctorId)
    {
        try
        {
            await _repository.VerifyAsync(doctorId);
            return new Response<string>(HttpStatusCode.OK, "Doctor VerifyAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateRatingAsync(int id, decimal rating, int total)
    {
        try
        {
            await _repository.UpdateRatingAsync(id, rating, total);
            return new Response<string>(HttpStatusCode.OK, "Doctor UpdateRatingAsync successfully");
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
            return new Response<string>(HttpStatusCode.OK, "Doctor deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetDoctorDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetDoctorDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var dto = _mapper.Map<List<GetDoctorDto>>(result);
        _cache.Set(cacheKey, dto, CacheOptions());
        return dto;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}
