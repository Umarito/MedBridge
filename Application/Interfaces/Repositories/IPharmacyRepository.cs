public interface IPharmacyRepository
{
    Task<Pharmacy?> GetByIdAsync(int id);
    Task<List<Pharmacy>> GetByCityAsync(string city);
    Task<List<Pharmacy>> GetNearbyAsync(decimal lat, decimal lon, decimal radiusKm);
    Task CreateAsync(Pharmacy pharmacy);
    Task UpdateAsync(Pharmacy pharmacy);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);
    Task<List<Pharmacy>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
