public interface IFamilyMemberService
{
    Task<List<GetFamilyMemberDto>> GetByOwnerIdAsync(string ownerId);
    Task<Response<GetFamilyMemberDto>> GetByIdAsync(int id);
    Task<Response<string>> CreateAsync(InsertFamilyMemberDto dto);
    Task<Response<string>> UpdateAsync(UpdateFamilyMemberDto dto);
    Task<Response<string>> DeleteAsync(int id);
    Task<List<GetFamilyMemberDto>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
