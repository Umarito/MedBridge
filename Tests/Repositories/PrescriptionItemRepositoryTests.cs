using Xunit;

public class PrescriptionItemRepositoryTests
{
    [Fact]
    public async Task GetByPrescriptionIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByPrescriptionIdAsyncTest));
        context.PrescriptionItems.Add(new PrescriptionItem { Id = 1, PrescriptionId = 1, DrugName = "D", Dosage = "1", Frequency = "1", DurationDays = 1 });
        await context.SaveChangesAsync();

        var repo = new PrescriptionItemRepository(context);
        var res = await repo.GetByPrescriptionIdAsync(1);

        Assert.Single(res);
    }

    [Fact]
    public async Task CreateRangeAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateRangeAsyncTest));
        var repo = new PrescriptionItemRepository(context);
        await repo.CreateRangeAsync(new List<PrescriptionItem> { new PrescriptionItem { Id = 2, PrescriptionId = 2, DrugName = "D", Dosage = "1", Frequency = "1", DurationDays = 1 } });
        Assert.Single(context.PrescriptionItems);
    }
}
