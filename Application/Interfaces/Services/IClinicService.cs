public interface IClinicService
{
    Task<Response<GetClinicDto>> GetByIdAsync(int id);
    Task<PagedResult<GetClinicDto>> GetPagedAsync(ClinicFilter filter, PagedQuery pagedQuery);
    Task<List<GetClinicDto>> GetByCityAsync(string city);
    Task<Response<string>> CreateAsync(InsertClinicDto dto);
    Task<Response<string>> UpdateAsync(UpdateClinicDto dto);
    Task<Response<string>> VerifyAsync(int id);
    Task<Response<string>> DeactivateAsync(int id);
    Task<Response<string>> ActivateAsync(int id);
    Task<Response<string>> DeleteAsync(int id);
    Task<List<GetClinicDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
