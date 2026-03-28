using Xunit;

public class SpecializationRepositoryTests
{
    [Fact]
    public async Task GetAllActiveAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetAllActiveAsyncTest));
        context.Specializations.Add(new Specialization { Id = 1, NameRus = "A", IsActive = true });
        context.Specializations.Add(new Specialization { Id = 2, NameRus = "B", IsActive = false });
        await context.SaveChangesAsync();

        var repo = new SpecializationRepository(context);
        var res = await repo.GetAllActiveAsync();

        Assert.Single(res);
    }

    [Fact]
    public async Task GetByIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByIdAsyncTest));
        context.Specializations.Add(new Specialization { Id = 3, NameRus = "A" });
        await context.SaveChangesAsync();

        var repo = new SpecializationRepository(context);
        var res = await repo.GetByIdAsync(3);

        Assert.NotNull(res);
    }

    [Fact]
    public async Task CreateAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateAsyncTest));
        var repo = new SpecializationRepository(context);
        await repo.CreateAsync(new Specialization { Id = 4, NameRus = "A" });
        Assert.Equal(1, context.Specializations.Count());
    }

    [Fact]
    public async Task UpdateAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(UpdateAsyncTest));
        var spec = new Specialization { Id = 5, NameRus = "A" };
        context.Specializations.Add(spec);
        await context.SaveChangesAsync();

        spec.NameRus = "Updated";
        var repo = new SpecializationRepository(context);
        await repo.UpdateAsync(spec);

        var updated = await repo.GetByIdAsync(5);
        Assert.Equal("Updated", updated.NameRus);
    }
}
