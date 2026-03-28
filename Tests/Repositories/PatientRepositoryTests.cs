using Xunit;

public class PatientRepositoryTests
{
    [Fact]
    public async Task GetByIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByIdAsyncTest));
        context.Patients.Add(new Patient { Id = 1, UserId = "u1" });
        await context.SaveChangesAsync();

        var repo = new PatientRepository(context);
        var res = await repo.GetByIdAsync(1);

        Assert.NotNull(res);
        Assert.Equal("u1", res.UserId);
    }

    [Fact]
    public async Task GetByUserIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByUserIdAsyncTest));
        context.Patients.Add(new Patient { Id = 2, UserId = "u2" });
        await context.SaveChangesAsync();

        var repo = new PatientRepository(context);
        var res = await repo.GetByUserIdAsync("u2");

        Assert.NotNull(res);
        Assert.Equal(2, res.Id);
    }

    [Fact]
    public async Task GetWithUserAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetWithUserAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u3", UserName = "u3", FirstName = "A", LastName = "B" });
        context.Patients.Add(new Patient { Id = 3, UserId = "u3" });
        await context.SaveChangesAsync();

        var repo = new PatientRepository(context);
        var res = await repo.GetWithUserAsync(3);

        Assert.NotNull(res);
        Assert.Equal("A", res.FirstName);
    }

    [Fact]
    public async Task CreateAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateAsyncTest));
        var repo = new PatientRepository(context);
        await repo.CreateAsync(new Patient { Id = 4, UserId = "u4" });
        Assert.Equal(1, context.Patients.Count());
    }

    [Fact]
    public async Task UpdateAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(UpdateAsyncTest));
        var patient = new Patient { Id = 5, UserId = "u5", Height = 170 };
        context.Patients.Add(patient);
        await context.SaveChangesAsync();

        patient.Height = 180;
        var repo = new PatientRepository(context);
        await repo.UpdateAsync(patient);

        var updated = await repo.GetByIdAsync(5);
        Assert.Equal(180, updated.Height);
    }
}
