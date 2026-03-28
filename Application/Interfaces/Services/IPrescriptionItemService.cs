public interface IPrescriptionItemService
{
    Task<List<GetPrescriptionItemDto>> GetByPrescriptionIdAsync(int prescriptionId);
    Task<Response<string>> CreateRangeAsync(IEnumerable<PrescriptionItem> items);
    Task<Response<string>> DeleteAsync(int id);
    Task<Response<GetPrescriptionItemDto>> GetByIdAsync(int id);
    Task<List<GetPrescriptionItemDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
