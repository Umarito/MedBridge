public interface ISpecializationRepository
{
    Task<List<Specialization>> GetAllActiveAsync();
    Task<Specialization?> GetByIdAsync(int id);
    Task CreateAsync(Specialization spec);
    Task UpdateAsync(Specialization spec);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);
    Task<List<Specialization>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
