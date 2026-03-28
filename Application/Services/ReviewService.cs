using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class ReviewService(IMapper mapper,IReviewRepository repository,ILogger<ReviewService> logger,IMemoryCache cache) : IReviewService
{
    private readonly IReviewRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<ReviewService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"ReviewService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<Response<GetReviewDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetReviewDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetReviewDto>(HttpStatusCode.NotFound, "Review not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetReviewDto>(result);
            var ok = new Response<GetReviewDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetReviewDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<PagedResult<GetReviewDto>> GetByDoctorAsync(int doctorId, int page, int size)
    {
        var cacheKey = BuildCacheKey("GetByDoctorAsync", doctorId, page, size);
        if (_cache.TryGetValue(cacheKey, out PagedResult<GetReviewDto> cached))
            return cached;
        var result = await _repository.GetByDoctorAsync(doctorId, page, size);
        var mapped = _mapper.Map<PagedResult<GetReviewDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<IEnumerable<GetReviewDto>> GetByPatientAsync(int patientId)
    {
        var cacheKey = BuildCacheKey("GetByPatientAsync", patientId);
        if (_cache.TryGetValue(cacheKey, out List<GetReviewDto> cached))
            return cached;
        var result = await _repository.GetByPatientAsync(patientId);
        var mapped = _mapper.Map<List<GetReviewDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<bool> ExistsForConsultationAsync(int consultationId)
    {
        return await _repository.ExistsForConsultationAsync(consultationId);
    }

    public async Task<Response<string>> CreateAsync(InsertReviewDto dto)
    {
        try
        {
            var entity = _mapper.Map<Review>(dto);
            await _repository.CreateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Review created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<decimal> GetAverageRatingAsync(int doctorId)
    {
        return await _repository.GetAverageRatingAsync(doctorId);
    }

    public async Task<Dictionary<int,int>> GetRatingDistributionAsync(int doctorId)
    {
        return await _repository.GetRatingDistributionAsync(doctorId);
    }

    public async Task<Response<string>> ModerateAsync(int id, bool isApproved)
    {
        try
        {
            await _repository.ModerateAsync(id, isApproved);
            return new Response<string>(HttpStatusCode.OK, "Review ModerateAsync successfully");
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
            return new Response<string>(HttpStatusCode.OK, "Review deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(UpdateReviewDto dto)
    {
        try
        {
            var entity = _mapper.Map<Review>(dto);
            await _repository.UpdateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Review updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<IEnumerable<GetReviewDto>>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out Response<IEnumerable<GetReviewDto>> cached))
            return cached;
        try
        {
            var result = await _repository.GetAllAsync();
            var dto = _mapper.Map<List<GetReviewDto>>(result);
            var ok = new Response<IEnumerable<GetReviewDto>>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<IEnumerable<GetReviewDto>>(HttpStatusCode.InternalServerError, "Internal Server Error");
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
