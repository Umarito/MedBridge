public interface IUserService
{
    Task<Response<GetUserDto>> GetByIdAsync(string id);
    Task<Response<GetUserDto>> GetByPhoneAsync(string phone);
    Task<Response<GetUserDto>> GetByEmailAsync(string email);
    Task<Response<string>> CreateAsync(InsertUserDto dto);
    Task<Response<string>> UpdateAsync(UpdateUserDto dto);
    Task<Response<string>> DeactivateAsync(string id);
    Task<bool> ExistsByPhoneAsync(string phone);
    Task<bool> ExistsAsync(string id);
    Task<Response<string>> ChangePasswordAsync(string id, string newHash);
    Task<Response<string>> AddAsync(InsertUserDto dto);
    Task<Response<string>> DeleteAsync(string userId);
    Task<PagedResult<GetUserDto>> GetAllUsersAsync(UserFilter filter, PagedQuery pagedQuery, CancellationToken ct);
    Task<List<GetUserDto>> GetAllAsync();
}
