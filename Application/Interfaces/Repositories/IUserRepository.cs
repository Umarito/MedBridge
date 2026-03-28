public interface IUserRepository
{
    Task<ApplicationUser?> GetByIdAsync(string id);
    Task<ApplicationUser?> GetByPhoneAsync(string phone);
    Task<ApplicationUser?> GetByEmailAsync(string email);
    Task<ApplicationUser> CreateAsync(ApplicationUser user);
    Task UpdateAsync(ApplicationUser user);
    Task DeactivateAsync(string id);
    Task<bool> ExistsByPhoneAsync(string phone);
    Task<bool> ExistsAsync(string id);
    Task ChangePasswordAsync(string id, string newHash);
    Task AddAsync(ApplicationUser user);
    Task DeleteAsync(string userId);
    Task<PagedResult<ApplicationUser>> GetAllUsersAsync(UserFilter filter, PagedQuery pagedQuery, CancellationToken ct);
    Task<List<ApplicationUser>> GetAllAsync();
}
