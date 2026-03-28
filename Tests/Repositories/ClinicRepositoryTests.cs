using Xunit;

public class ClinicRepositoryTests
{
    [Fact]
    public async Task GetByIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByIdAsyncTest));
        context.Clinics.Add(new Clinic { Id = 1, Name = "C", Address = "A", PhoneNumber = "1", City = "D" });
        await context.SaveChangesAsync();

        var repo = new ClinicRepository(context);
        var res = await repo.GetByIdAsync(1);

        Assert.NotNull(res);
    }

    [Fact]
    public async Task GetPagedAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetPagedAsyncTest));
        context.Clinics.Add(new Clinic { Id = 2, Name = "C", Address = "A", PhoneNumber = "1", City = "City" });
        await context.SaveChangesAsync();

        var repo = new ClinicRepository(context);
        var res = await repo.GetPagedAsync(new ClinicFilter { City = "City" }, new PagedQuery { Page = 1, PageSize = 10 });

        Assert.Single(res.Items);
    }

    [Fact]
    public async Task GetByCityAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByCityAsyncTest));
        context.Clinics.Add(new Clinic { Id = 3, Name = "C", Address = "A", PhoneNumber = "1", City = "X", IsActive = true });
        await context.SaveChangesAsync();

        var repo = new ClinicRepository(context);
        var res = await repo.GetByCityAsync("X");

        Assert.Single(res);
    }

    [Fact]
    public async Task CreateUpdateVerifyDeactivateAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateUpdateVerifyDeactivateAsyncTest));
        var repo = new ClinicRepository(context);
        var clinic = new Clinic { Id = 4, Name = "C", Address = "A", PhoneNumber = "1", City = "D" };
        await repo.CreateAsync(clinic);

        clinic.Name = "Updated";
        await repo.UpdateAsync(clinic);
        await repo.VerifyAsync(4);
        await repo.DeactivateAsync(4);

        var updated = await repo.GetByIdAsync(4);
        Assert.False(updated.IsActive);
    }
}
