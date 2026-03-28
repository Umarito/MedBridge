public interface IFamilyMemberRepository
{
    Task<List<FamilyMember>> GetByOwnerIdAsync(string ownerId);
    Task<FamilyMember?> GetByIdAsync(int id);
    Task CreateAsync(FamilyMember member);
    Task UpdateAsync(FamilyMember member);
    Task DeleteAsync(int id);
    Task<List<FamilyMember>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
