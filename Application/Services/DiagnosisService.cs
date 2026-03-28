using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class DiagnosisService(IMapper mapper,IDiagnosisRepository repository,ILogger<DiagnosisService> logger,IMemoryCache cache) : IDiagnosisService
{
    private readonly IDiagnosisRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<DiagnosisService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"DiagnosisService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<List<GetDiagnosisDto>> GetByPatientAsync(int patientId)
    {
        var cacheKey = BuildCacheKey("GetByPatientAsync", patientId);
        if (_cache.TryGetValue(cacheKey, out List<GetDiagnosisDto> cached))
            return cached;
        var result = await _repository.GetByPatientAsync(patientId);
        var mapped = _mapper.Map<List<GetDiagnosisDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<List<GetDiagnosisDto>> GetActiveByPatientAsync(int patientId)
    {
        var cacheKey = BuildCacheKey("GetActiveByPatientAsync", patientId);
        if (_cache.TryGetValue(cacheKey, out List<GetDiagnosisDto> cached))
            return cached;
        var result = await _repository.GetActiveByPatientAsync(patientId);
        var mapped = _mapper.Map<List<GetDiagnosisDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<Response<string>> CreateAsync(InsertDiagnosisDto dto)
    {
        try
        {
            var entity = _mapper.Map<Diagnosis>(dto);
            await _repository.CreateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Diagnosis created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateStatusAsync(int id, DiagnosisStatus status)
    {
        try
        {
            await _repository.UpdateStatusAsync(id, status);
            return new Response<string>(HttpStatusCode.OK, "Diagnosis UpdateStatusAsync successfully");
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
            return new Response<string>(HttpStatusCode.OK, "Diagnosis deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<GetDiagnosisDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetDiagnosisDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetDiagnosisDto>(HttpStatusCode.NotFound, "Diagnosis not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetDiagnosisDto>(result);
            var ok = new Response<GetDiagnosisDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetDiagnosisDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetDiagnosisDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetDiagnosisDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var mapped = _mapper.Map<List<GetDiagnosisDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}