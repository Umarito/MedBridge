using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Dapper;

public class UserRepository(ApplicationDbContext applicationDBContext) : IUserRepository
{
    private readonly ApplicationDbContext _context = applicationDBContext;
    private bool IsInMemory() => _context.Database.ProviderName?.Contains("InMemory") == true;

    public async Task<ApplicationUser?> GetByIdAsync(string id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<ApplicationUser?> GetByPhoneAsync(string phone)
    {
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.PhoneNumber == phone);
    }

    public async Task<ApplicationUser?> GetByEmailAsync(string email)
    {
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task<ApplicationUser> CreateAsync(ApplicationUser user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task UpdateAsync(ApplicationUser user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task DeactivateAsync(string id)
    {
        if (IsInMemory())
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (user != null)
            {
                user.IsActive = false;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Users
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsActive, false));
    }

    public async Task<bool> ExistsByPhoneAsync(string phone)
    {
        return await _context.Users.AnyAsync(x => x.PhoneNumber == phone);
    }

    public async Task ChangePasswordAsync(string id, string newHash)
    {
        if (IsInMemory())
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (user != null)
            {
                user.PasswordHash = newHash;
                await _context.SaveChangesAsync();
            }
            return;
        }
        await _context.Users
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.PasswordHash, newHash));
    }

    public async Task AddAsync(ApplicationUser user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(string userId)
    {
        var delete = await _context.Users.FindAsync(userId);
        if (delete == null) return;
        _context.RemoveRange(delete);
        await _context.SaveChangesAsync();
    }

    public async Task<PagedResult<ApplicationUser>> GetAllUsersAsync(UserFilter filter, PagedQuery pagedQuery, CancellationToken ct)
    {
        var page = pagedQuery.Page <= 0 ? 1 : pagedQuery.Page;
        var pageSize = pagedQuery.PageSize <= 0 ? 10 : pagedQuery.PageSize;

        IQueryable<ApplicationUser> query = _context.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter?.FirstName))
            query = query.Where(x => x.FirstName.Contains(filter.FirstName));

        if (!string.IsNullOrWhiteSpace(filter?.LastName))
            query = query.Where(x => x.LastName.Contains(filter.LastName));

        if (!string.IsNullOrWhiteSpace(filter?.MiddleName))
            query = query.Where(x => x.MiddleName != null && x.MiddleName.Contains(filter.MiddleName));

        if (!string.IsNullOrWhiteSpace(filter?.PhoneNumber))
            query = query.Where(x => x.PhoneNumber != null && x.PhoneNumber.Contains(filter.PhoneNumber));

        if (!string.IsNullOrWhiteSpace(filter?.Email))
            query = query.Where(x => x.Email != null && x.Email.Contains(filter.Email));

        if (!string.IsNullOrWhiteSpace(filter?.UserName))
            query = query.Where(x => x.UserName != null && x.UserName.Contains(filter.UserName));

        if (filter?.IsActive != null)
            query = query.Where(x => x.IsActive == filter.IsActive);

        if (filter?.Role != null)
            query = query.Where(x => x.Role == filter.Role);

        if (filter?.Language != null)
            query = query.Where(x => x.Language == filter.Language);

        if (filter?.Gender != null)
            query = query.Where(x => x.Gender == filter.Gender);

        if (filter?.IsPhoneVerified != null)
            query = query.Where(x => x.IsPhoneVerified == filter.IsPhoneVerified);

        var totalCount = await query.CountAsync(ct);

        query = query
            .OrderBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        var items = await query.ToListAsync(ct);

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResult<ApplicationUser>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<List<ApplicationUser>> GetAllAsync()
    {
        return await _context.Users.AsNoTracking().ToListAsync();
    }

    public async Task<bool> ExistsAsync(string id)
    {
        return await _context.Users.AnyAsync(x => x.Id == id);
    }
}
