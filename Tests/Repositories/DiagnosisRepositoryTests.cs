using Xunit;

public class DiagnosisRepositoryTests
{
    [Fact]
    public async Task GetByPatientAndActiveAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByPatientAndActiveAsyncTest));
        context.Diagnoses.Add(new Diagnosis { Id = 1, PatientId = 1, DoctorId = 1, Name = "D", DiagnosedAt = DateTime.UtcNow, Status = DiagnosisStatus.Active });
        await context.SaveChangesAsync();

        var repo = new DiagnosisRepository(context);
        var all = await repo.GetByPatientAsync(1);
        var active = await repo.GetActiveByPatientAsync(1);

        Assert.Single(all);
        Assert.Single(active);
    }

    [Fact]
    public async Task CreateAndUpdateStatusAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateAndUpdateStatusAsyncTest));
        var repo = new DiagnosisRepository(context);
        await repo.CreateAsync(new Diagnosis { Id = 2, PatientId = 2, DoctorId = 1, Name = "D", DiagnosedAt = DateTime.UtcNow });
        await repo.UpdateStatusAsync(2, DiagnosisStatus.Resolved);

        var updated = await context.Diagnoses.FindAsync(2);
        Assert.Equal(DiagnosisStatus.Resolved, updated.Status);
    }
}
