using Xunit;

public class FamilyMemberRepositoryTests
{
    [Fact]
    public async Task GetByOwnerIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByOwnerIdAsyncTest));
        context.FamilyMembers.Add(new FamilyMember { Id = 1, OwnerId = "u1", FirstName = "A", LastName = "B" });
        await context.SaveChangesAsync();

        var repo = new FamilyMemberRepository(context);
        var res = await repo.GetByOwnerIdAsync("u1");

        Assert.Single(res);
    }

    [Fact]
    public async Task GetByIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByIdAsyncTest));
        context.FamilyMembers.Add(new FamilyMember { Id = 2, OwnerId = "u2", FirstName = "A", LastName = "B" });
        await context.SaveChangesAsync();

        var repo = new FamilyMemberRepository(context);
        var res = await repo.GetByIdAsync(2);

        Assert.NotNull(res);
    }

    [Fact]
    public async Task CreateAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateAsyncTest));
        var repo = new FamilyMemberRepository(context);
        await repo.CreateAsync(new FamilyMember { Id = 3, OwnerId = "u3", FirstName = "A", LastName = "B" });
        Assert.Equal(1, context.FamilyMembers.Count());
    }

    [Fact]
    public async Task UpdateAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(UpdateAsyncTest));
        var member = new FamilyMember { Id = 4, OwnerId = "u4", FirstName = "A", LastName = "B" };
        context.FamilyMembers.Add(member);
        await context.SaveChangesAsync();

        member.FirstName = "Updated";
        var repo = new FamilyMemberRepository(context);
        await repo.UpdateAsync(member);

        var updated = await repo.GetByIdAsync(4);
        Assert.Equal("Updated", updated.FirstName);
    }

    [Fact]
    public async Task DeleteAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(DeleteAsyncTest));
        context.FamilyMembers.Add(new FamilyMember { Id = 5, OwnerId = "u5", FirstName = "A", LastName = "B" });
        await context.SaveChangesAsync();

        var repo = new FamilyMemberRepository(context);
        await repo.DeleteAsync(5);

        Assert.Empty(context.FamilyMembers);
    }
}
