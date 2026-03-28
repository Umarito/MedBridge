public interface ISpecializationService
{
    Task<List<GetSpecializationDto>> GetAllActiveAsync();
    Task<Response<GetSpecializationDto>> GetByIdAsync(int id);
    Task<Response<string>> CreateAsync(InsertSpecializationDto dto);
    Task<Response<string>> UpdateAsync(UpdateSpecializationDto dto);
    Task<Response<string>> DeleteAsync(int id);
    Task<Response<string>> ActivateAsync(int id);
    Task<Response<string>> DeactivateAsync(int id);
    Task<List<GetSpecializationDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
