using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using AutoMapper;

public class PaymentService(IMapper mapper,IPaymentRepository repository,ILogger<PaymentService> logger,IMemoryCache cache) : IPaymentService
{
    private readonly IPaymentRepository _repository = repository;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<PaymentService> _logger = logger;
    private readonly IMemoryCache _cache = cache;
            private string BuildCacheKey(string method, params object?[] parts)
    {
        var keyParts = parts.Select(p => p == null ? "null" : p.ToString());
        return $"PaymentService:{method}:{string.Join("|", keyParts)}";
    }

    private MemoryCacheEntryOptions CacheOptions() => new MemoryCacheEntryOptions()
        .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
        .SetSlidingExpiration(TimeSpan.FromMinutes(1))
        .SetPriority(CacheItemPriority.High);
    public async Task<Response<GetPaymentDto>> GetByIdAsync(int id)
    {
        var cacheKey = BuildCacheKey("GetByIdAsync", id);
        if (_cache.TryGetValue(cacheKey, out Response<GetPaymentDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
            {
                var notFound = new Response<GetPaymentDto>(HttpStatusCode.NotFound, "Payment not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetPaymentDto>(result);
            var ok = new Response<GetPaymentDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetPaymentDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<GetPaymentDto>> GetByReferenceAsync(int referenceId, PaymentReferenceType type)
    {
        var cacheKey = BuildCacheKey("GetByReferenceAsync", referenceId, type);
        if (_cache.TryGetValue(cacheKey, out Response<GetPaymentDto> cached))
            return cached;
        try
        {
            var result = await _repository.GetByReferenceAsync(referenceId, type);
            if (result == null)
            {
                var notFound = new Response<GetPaymentDto>(HttpStatusCode.NotFound, "Payment not found");
                _cache.Set(cacheKey, notFound, CacheOptions());
                return notFound;
            }
            var dto = _mapper.Map<GetPaymentDto>(result);
            var ok = new Response<GetPaymentDto>(HttpStatusCode.OK, "OK", dto);
            _cache.Set(cacheKey, ok, CacheOptions());
            return ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<GetPaymentDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<PagedResult<GetPaymentDto>> GetByPayerAsync(string payerId, int page, int size)
    {
        var cacheKey = BuildCacheKey("GetByPayerAsync", payerId, page, size);
        if (_cache.TryGetValue(cacheKey, out PagedResult<GetPaymentDto> cached))
            return cached;
        var result = await _repository.GetByPayerAsync(payerId, page, size);
        var mapped = _mapper.Map<PagedResult<GetPaymentDto>>(result);
        _cache.Set(cacheKey, mapped, CacheOptions());
        return mapped;
    }

    public async Task<Response<string>> CreateAsync(InsertPaymentDto dto)
    {
        try
        {
            var entity = _mapper.Map<Payment>(dto);
            await _repository.CreateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Payment created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateStatusAsync(int id, PaymentStatus status, string? externalId)
    {
        try
        {
            await _repository.UpdateStatusAsync(id, status, externalId);
            return new Response<string>(HttpStatusCode.OK, "Payment UpdateStatusAsync successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<decimal> GetTotalSpentAsync(int patientId)
    {
        return await _repository.GetTotalSpentAsync(patientId);
    }

    public async Task<decimal> GetRevenueByDoctorAsync(int doctorId, DateTime from, DateTime to)
    {
        return await _repository.GetRevenueByDoctorAsync(doctorId, from, to);
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        try
        {
            await _repository.DeleteAsync(id);
            return new Response<string>(HttpStatusCode.OK, "Payment deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(UpdatePaymentDto dto)
    {
        try
        {
            var entity = _mapper.Map<Payment>(dto);
            await _repository.UpdateAsync(entity);
            return new Response<string>(HttpStatusCode.OK, "Payment updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<List<GetPaymentDto>> GetAllAsync()
    {
        var cacheKey = BuildCacheKey("GetAllAsync");
        if (_cache.TryGetValue(cacheKey, out List<GetPaymentDto> cached))
            return cached;
        var result = await _repository.GetAllAsync();
        var dto = _mapper.Map<List<GetPaymentDto>>(result);
        _cache.Set(cacheKey, dto, CacheOptions());
        return dto;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _repository.ExistsAsync(id);
    }
}
