public interface IPharmacyDrugRepository
{
    Task<List<PharmacyDrugDto>> GetAvailableByDrugAsync(int drugId);
    Task<List<PharmacyDrugDto>> GetAvailableInCityAsync(int drugId, string city);
    Task<List<PharmacyDrug>> GetByPharmacyIdAsync(int pharmacyId);
    Task UpdateAvailabilityAsync(int pharmacyId, int drugId, bool isAvailable, decimal price);
    Task DeleteAsync(int id);
    Task<PharmacyDrug?> GetByIdAsync(int id);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);
    Task<List<PharmacyDrug>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
