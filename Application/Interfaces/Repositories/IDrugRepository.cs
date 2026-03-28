public interface IDrugRepository
{
    Task<Drug?> GetByIdAsync(int id);
    Task<IEnumerable<Drug>> SearchAsync(string query, DrugCategory? category);
    Task<List<Drug>> GetByNameAsync(string name);
    Task CreateAsync(Drug drug);
    Task UpdateAsync(Drug drug);
    Task DeleteAsync(int id);
    Task<List<Drug>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
