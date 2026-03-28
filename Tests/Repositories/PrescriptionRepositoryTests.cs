using Xunit;

public class PrescriptionRepositoryTests
{
    [Fact]
    public async Task GetByIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByIdAsyncTest));
        context.Prescriptions.Add(new Prescription { Id = 1, ConsultationId = 1, DoctorId = 1, PatientId = 1, IssuedAt = DateTime.UtcNow, ExpiresAt = DateTime.UtcNow.AddDays(1) });
        await context.SaveChangesAsync();

        var repo = new PrescriptionRepository(context);
        var res = await repo.GetByIdAsync(1);

        Assert.NotNull(res);
    }

    [Fact]
    public async Task GetWithItemsAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetWithItemsAsyncTest));
        context.Prescriptions.Add(new Prescription { Id = 2, ConsultationId = 2, DoctorId = 1, PatientId = 1, IssuedAt = DateTime.UtcNow, ExpiresAt = DateTime.UtcNow.AddDays(1) });
        context.PrescriptionItems.Add(new PrescriptionItem { Id = 1, PrescriptionId = 2, DrugName = "D", Dosage = "1", Frequency = "1", DurationDays = 1 });
        await context.SaveChangesAsync();

        var repo = new PrescriptionRepository(context);
        var res = await repo.GetWithItemsAsync(2);

        Assert.NotNull(res);
        Assert.Single(res.Items);
    }

    [Fact]
    public async Task GetByPatientAndActiveAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByPatientAndActiveAsyncTest));
        context.Prescriptions.Add(new Prescription { Id = 3, ConsultationId = 3, DoctorId = 1, PatientId = 3, IssuedAt = DateTime.UtcNow, ExpiresAt = DateTime.UtcNow.AddDays(1), Status = PrescriptionStatus.Active });
        await context.SaveChangesAsync();

        var repo = new PrescriptionRepository(context);
        var all = await repo.GetByPatientAsync(3);
        var active = await repo.GetActiveByPatientAsync(3);

        Assert.Single(all);
        Assert.Single(active);
    }

    [Fact]
    public async Task CreateWithItemsAndUpdateStatusTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateWithItemsAndUpdateStatusTest));
        var repo = new PrescriptionRepository(context);
        var pres = new Prescription { Id = 4, ConsultationId = 4, DoctorId = 1, PatientId = 4, IssuedAt = DateTime.UtcNow, ExpiresAt = DateTime.UtcNow.AddDays(1) };
        var items = new List<PrescriptionItem> { new PrescriptionItem { Id = 2, DrugName = "D", Dosage = "1", Frequency = "1", DurationDays = 1 } };
        await repo.CreateWithItemsAsync(pres, items);

        await repo.UpdateStatusAsync(4, PrescriptionStatus.Used);
        var updated = await repo.GetByIdAsync(4);
        Assert.Equal(PrescriptionStatus.Used, updated.Status);
    }
}
