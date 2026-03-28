public interface IPharmacyService
{
    Task<Response<GetPharmacyDto>> GetByIdAsync(int id);
    Task<List<GetPharmacyDto>> GetByCityAsync(string city);
    Task<List<GetPharmacyDto>> GetNearbyAsync(decimal lat, decimal lon, decimal radiusKm);
    Task<Response<string>> CreateAsync(InsertPharmacyDto dto);
    Task<Response<string>> UpdateAsync(UpdatePharmacyDto dto);
    Task<Response<string>> DeleteAsync(int id);
    Task<Response<string>> ActivateAsync(int id);
    Task<Response<string>> DeactivateAsync(int id);
    Task<List<GetPharmacyDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
