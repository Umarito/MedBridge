public interface IDrugService
{
    Task<Response<GetDrugDto>> GetByIdAsync(int id);
    Task<IEnumerable<GetDrugDto>> SearchAsync(string query, DrugCategory? category);
    Task<List<GetDrugDto>> GetByNameAsync(string name);
    Task<Response<string>> CreateAsync(InsertDrugDto dto);
    Task<Response<string>> UpdateAsync(UpdateDrugDto dto);
    Task<Response<string>> DeleteAsync(int id);
    Task<List<GetDrugDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
