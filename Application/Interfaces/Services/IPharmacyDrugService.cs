public interface IPharmacyDrugService
{
    Task<List<PharmacyDrugDto>> GetAvailableByDrugAsync(int drugId);
    Task<List<PharmacyDrugDto>> GetAvailableInCityAsync(int drugId, string city);
    Task<List<GetPharmacyDrugDto>> GetByPharmacyIdAsync(int pharmacyId);
    Task<Response<string>> UpdateAvailabilityAsync(int pharmacyId, int drugId, bool isAvailable, decimal price);
    Task<Response<string>> DeleteAsync(int id);
    Task<Response<GetPharmacyDrugDto>> GetByIdAsync(int id);
    Task<Response<string>> ActivateAsync(int id);
    Task<Response<string>> DeactivateAsync(int id);
    Task<List<GetPharmacyDrugDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
