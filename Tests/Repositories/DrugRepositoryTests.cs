using Xunit;

public class DrugRepositoryTests
{
    [Fact]
    public async Task GetByIdAndSearchTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByIdAndSearchTest));
        context.Set<Drug>().Add(new Drug { Id = 1, Name = "Aspirin", Category = DrugCategory.Analgesic, Form = DrugForm.Tablet });
        await context.SaveChangesAsync();

        var repo = new DrugRepository(context);
        Assert.NotNull(await repo.GetByIdAsync(1));
        var search = await repo.SearchAsync("Asp", null);
        Assert.Single(search);
    }

    [Fact]
    public async Task GetByNameAndCreateTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByNameAndCreateTest));
        var repo = new DrugRepository(context);
        await repo.CreateAsync(new Drug { Id = 2, Name = "Ibuprofen", Category = DrugCategory.Analgesic, Form = DrugForm.Tablet });

        var byName = await repo.GetByNameAsync("Ibuprofen");
        Assert.Single(byName);
    }
}
