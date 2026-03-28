public interface IPrescriptionItemRepository
{
    Task<List<PrescriptionItem>> GetByPrescriptionIdAsync(int prescriptionId);
    Task CreateRangeAsync(IEnumerable<PrescriptionItem> items);
    Task DeleteAsync(int id);
    Task UpdateAsync(PrescriptionItem item);
    Task<PrescriptionItem?> GetByIdAsync(int id);
    Task<List<PrescriptionItem>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
