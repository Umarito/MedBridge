using Xunit;

public class MedicalRecordRepositoryTests
{
    [Fact]
    public async Task GetByIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByIdAsyncTest));
        context.MedicalRecords.Add(new MedicalRecord { Id = 1, PatientId = 1, Title = "T", Type = MedicalRecordType.LabResult, RecordDate = DateTime.UtcNow });
        await context.SaveChangesAsync();

        var repo = new MedicalRecordRepository(context);
        var res = await repo.GetByIdAsync(1);

        Assert.NotNull(res);
    }

    [Fact]
    public async Task GetByPatientSharedConsultationTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByPatientSharedConsultationTest));
        context.MedicalRecords.Add(new MedicalRecord { Id = 2, PatientId = 2, Title = "T", Type = MedicalRecordType.LabResult, RecordDate = DateTime.UtcNow, IsSharedWithDoctor = true, ConsultationId = 1 });
        await context.SaveChangesAsync();

        var repo = new MedicalRecordRepository(context);
        var byPatient = await repo.GetByPatientAsync(2, MedicalRecordType.LabResult);
        var shared = await repo.GetSharedWithDoctorAsync(2);
        var byConsult = await repo.GetByConsultationAsync(1);

        Assert.Single(byPatient);
        Assert.Single(shared);
        Assert.Single(byConsult);
    }

    [Fact]
    public async Task CreateUpdateShareDeleteAndTotalSizeTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateUpdateShareDeleteAndTotalSizeTest));
        var repo = new MedicalRecordRepository(context);
        var record = new MedicalRecord { Id = 3, PatientId = 3, Title = "T", Type = MedicalRecordType.LabResult, RecordDate = DateTime.UtcNow, FileSize = 100 };
        await repo.CreateAsync(record);
        await repo.UpdateShareStatusAsync(3, true);

        var total = await repo.GetTotalSizeByPatientAsync(3);
        Assert.Equal(100, total);

        await repo.DeleteAsync(3);
        Assert.Empty(context.MedicalRecords);
    }
}
