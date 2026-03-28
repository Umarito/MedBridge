using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class MedicalRecordService(IMapper mapper,IMedicalRecordRepository repository,ILogger<MedicalRecordService> logger,IMemoryCache cache) : IMedicalRecordService
{
    private readonly IMedicalRecordRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<MedicalRecordService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"MedicalRecordService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<Response<GetMedicalRecordDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetMedicalRecordDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetMedicalRecordDto>(HttpStatusCode.NotFound, "MedicalRecord not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetMedicalRecordDto>(result);
            var ok = new Response<GetMedicalRecordDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetMedicalRecordDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetMedicalRecordDto>> GetByPatientAsync(int patientId, MedicalRecordType? type)
    {
        var cacheKey = BuildCacheKey("GetByPatientAsync", patientId, type);
        if (_cache.TryGetValue(cacheKey, out List<GetMedicalRecordDto> cached))
            return cached;
        var result = await _repository.GetByPatientAsync(patientId, type);
        var mapped = _mapper.Map<List<GetMedicalRecordDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<List<GetMedicalRecordDto>> GetSharedWithDoctorAsync(int patientId)
    {
        var cacheKey = BuildCacheKey("GetSharedWithDoctorAsync", patientId);
        if (_cache.TryGetValue(cacheKey, out List<GetMedicalRecordDto> cached))
            return cached;
        var result = await _repository.GetSharedWithDoctorAsync(patientId);
        var mapped = _mapper.Map<List<GetMedicalRecordDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<List<GetMedicalRecordDto>> GetByConsultationAsync(int consultationId)
    {
        var cacheKey = BuildCacheKey("GetByConsultationAsync", consultationId);
        if (_cache.TryGetValue(cacheKey, out List<GetMedicalRecordDto> cached))
            return cached;
        var result = await _repository.GetByConsultationAsync(consultationId);
        var mapped = _mapper.Map<List<GetMedicalRecordDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<Response<string>> CreateAsync(InsertMedicalRecordDto dto)
    {
        try
        {
            var entity = _mapper.Map<MedicalRecord>(dto);
            await _repository.CreateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "MedicalRecord created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateShareStatusAsync(int id, bool isShared)
    {
        try
        {
            await _repository.UpdateShareStatusAsync(id, isShared);
            return new Response<string>(HttpStatusCode.OK, "MedicalRecord UpdateShareStatusAsync successfully");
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
            return new Response<string>(HttpStatusCode.OK, "MedicalRecord DeleteAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<long> GetTotalSizeByPatientAsync(int patientId)
    {
        return await _repository.GetTotalSizeByPatientAsync(patientId);
    }

    public async Task<Response<string>> UpdateAsync(UpdateMedicalRecordDto dto)
    {
        try
        {
            var entity = _mapper.Map<MedicalRecord>(dto);
            await _repository.UpdateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "MedicalRecord updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetMedicalRecordDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetMedicalRecordDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var dto = _mapper.Map<List<GetMedicalRecordDto>>(result);
        _cache.Set(cacheKey, dto, CacheOptions());
        return dto;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}
