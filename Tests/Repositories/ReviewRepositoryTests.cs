using Xunit;

public class ReviewRepositoryTests
{
    [Fact]
    public async Task GetByIdAndDoctorAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByIdAndDoctorAsyncTest));
        context.Reviews.Add(new Review { Id = 1, DoctorId = 1, PatientId = 1, ConsultationId = 1, Rating = 5, IsModerated = true });
        await context.SaveChangesAsync();

        var repo = new ReviewRepository(context);
        var byId = await repo.GetByIdAsync(1);
        var paged = await repo.GetByDoctorAsync(1, 1, 10);

        Assert.NotNull(byId);
        Assert.Single(paged.Items);
    }

    [Fact]
    public async Task GetByPatientAndExistsTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByPatientAndExistsTest));
        context.Reviews.Add(new Review { Id = 2, DoctorId = 2, PatientId = 2, ConsultationId = 2, Rating = 4, IsModerated = true });
        await context.SaveChangesAsync();

        var repo = new ReviewRepository(context);
        var byPatient = await repo.GetByPatientAsync(2);
        var exists = await repo.ExistsForConsultationAsync(2);

        Assert.Single(byPatient);
        Assert.True(exists);
    }

    [Fact]
    public async Task CreateAverageDistributionModerateTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateAverageDistributionModerateTest));
        var repo = new ReviewRepository(context);
        await repo.CreateAsync(new Review { Id = 3, DoctorId = 3, PatientId = 3, ConsultationId = 3, Rating = 5, IsModerated = true });
        var avg = await repo.GetAverageRatingAsync(3);
        var dist = await repo.GetRatingDistributionAsync(3);
        await repo.ModerateAsync(3, true);

        Assert.Equal(5, avg);
        Assert.True(dist.ContainsKey(5));
    }
}
