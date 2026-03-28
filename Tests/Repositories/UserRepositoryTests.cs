using Xunit;

public class UserRepositoryTests
{
    [Fact]
    public async Task GetByIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByIdAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u1", UserName = "u1", FirstName = "A", LastName = "B" });
        await context.SaveChangesAsync();

        var repo = new UserRepository(context);
        var res = await repo.GetByIdAsync("u1");

        Assert.NotNull(res);
        Assert.Equal("A", res.FirstName);
    }

    [Fact]
    public async Task GetByPhoneAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByPhoneAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u2", UserName = "u2", FirstName = "A", LastName = "B", PhoneNumber = "123" });
        await context.SaveChangesAsync();

        var repo = new UserRepository(context);
        var res = await repo.GetByPhoneAsync("123");

        Assert.NotNull(res);
        Assert.Equal("u2", res.Id);
    }

    [Fact]
    public async Task GetByEmailAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByEmailAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u3", UserName = "u3", FirstName = "A", LastName = "B", Email = "a@b.com" });
        await context.SaveChangesAsync();

        var repo = new UserRepository(context);
        var res = await repo.GetByEmailAsync("a@b.com");

        Assert.NotNull(res);
        Assert.Equal("u3", res.Id);
    }

    [Fact]
    public async Task CreateAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateAsyncTest));
        var repo = new UserRepository(context);

        await repo.CreateAsync(new ApplicationUser { Id = "u4", UserName = "u4", FirstName = "A", LastName = "B" });

        Assert.Equal(1, context.Users.Count());
    }

    [Fact]
    public async Task UpdateAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(UpdateAsyncTest));
        var user = new ApplicationUser { Id = "u5", UserName = "u5", FirstName = "A", LastName = "B" };
        context.Users.Add(user);
        await context.SaveChangesAsync();

        user.FirstName = "Updated";
        var repo = new UserRepository(context);
        await repo.UpdateAsync(user);

        var updated = await repo.GetByIdAsync("u5");
        Assert.Equal("Updated", updated.FirstName);
    }

    [Fact]
    public async Task DeactivateAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(DeactivateAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u6", UserName = "u6", FirstName = "A", LastName = "B", IsActive = true });
        await context.SaveChangesAsync();

        var repo = new UserRepository(context);
        await repo.DeactivateAsync("u6");

        var updated = await repo.GetByIdAsync("u6");
        Assert.False(updated.IsActive);
    }

    [Fact]
    public async Task ExistsByPhoneAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(ExistsByPhoneAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u7", UserName = "u7", FirstName = "A", LastName = "B", PhoneNumber = "999" });
        await context.SaveChangesAsync();

        var repo = new UserRepository(context);
        var exists = await repo.ExistsByPhoneAsync("999");

        Assert.True(exists);
    }

    [Fact]
    public async Task ChangePasswordAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(ChangePasswordAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u8", UserName = "u8", FirstName = "A", LastName = "B", PasswordHash = "old" });
        await context.SaveChangesAsync();

        var repo = new UserRepository(context);
        await repo.ChangePasswordAsync("u8", "new");

        var updated = await repo.GetByIdAsync("u8");
        Assert.Equal("new", updated.PasswordHash);
    }

    [Fact]
    public async Task AddAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(AddAsyncTest));
        var repo = new UserRepository(context);
        await repo.AddAsync(new ApplicationUser { Id = "u9", UserName = "u9", FirstName = "A", LastName = "B" });

        Assert.Equal(1, context.Users.Count());
    }

    [Fact]
    public async Task DeleteAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(DeleteAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u10", UserName = "u10", FirstName = "A", LastName = "B" });
        await context.SaveChangesAsync();

        var repo = new UserRepository(context);
        await repo.DeleteAsync("u10");

        Assert.Equal(0, context.Users.Count());
    }

    [Fact]
    public async Task GetAllUsersAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetAllUsersAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u11", UserName = "u11", FirstName = "Ali", LastName = "A" });
        context.Users.Add(new ApplicationUser { Id = "u12", UserName = "u12", FirstName = "Bob", LastName = "B" });
        await context.SaveChangesAsync();

        var repo = new UserRepository(context);
        var res = await repo.GetAllUsersAsync(new UserFilter { FirstName = "Ali" }, new PagedQuery { Page = 1, PageSize = 10 }, CancellationToken.None);

        Assert.Single(res.Items);
    }

    [Fact]
    public async Task GetAllAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetAllAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u13", UserName = "u13", FirstName = "A", LastName = "B" });
        await context.SaveChangesAsync();

        var repo = new UserRepository(context);
        var res = await repo.GetAllAsync();

        Assert.Single(res);
    }
}
