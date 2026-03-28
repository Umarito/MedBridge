public interface IClinicRepository
{
    Task<Clinic?> GetByIdAsync(int id);
    Task<PagedResult<Clinic>> GetPagedAsync(ClinicFilter filter, PagedQuery pagedQuery);
    Task<List<Clinic>> GetByCityAsync(string city);
    Task CreateAsync(Clinic clinic);
    Task UpdateAsync(Clinic clinic);
    Task VerifyAsync(int id);
    Task DeactivateAsync(int id);
    Task ActivateAsync(int id);
    Task DeleteAsync(int id);
    Task<List<Clinic>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
