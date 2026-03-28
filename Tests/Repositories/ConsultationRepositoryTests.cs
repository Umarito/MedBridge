using Xunit;

public class ConsultationRepositoryTests
{
    [Fact]
    public async Task GetByIdAndAppointmentIdTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByIdAndAppointmentIdTest));
        context.Consultations.Add(new Consultation { Id = 1, AppointmentId = 1, DoctorId = 1, PatientId = 1 });
        await context.SaveChangesAsync();

        var repo = new ConsultationRepository(context);
        Assert.NotNull(await repo.GetByIdAsync(1));
        Assert.NotNull(await repo.GetByAppointmentIdAsync(1));
    }

    [Fact]
    public async Task GetWithMessagesAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetWithMessagesAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u1", UserName = "u1", FirstName = "D", LastName = "L" });
        context.Users.Add(new ApplicationUser { Id = "u2", UserName = "u2", FirstName = "P", LastName = "L" });
        context.Doctors.Add(new Doctor { Id = 1, UserId = "u1", SpecializationId = 1, LicenseNumber = "L", Education = "E" });
        context.Patients.Add(new Patient { Id = 1, UserId = "u2" });
        context.Consultations.Add(new Consultation { Id = 2, AppointmentId = 2, DoctorId = 1, PatientId = 1 });
        context.Messages.Add(new Message { Id = 1, ConsultationId = 2, SenderId = "u1", SenderRole = UserRole.Doctor, Content = "Hi", SentAt = DateTime.UtcNow });
        await context.SaveChangesAsync();

        var repo = new ConsultationRepository(context);
        var res = await repo.GetWithMessagesAsync(2);

        Assert.NotNull(res);
        Assert.Single(res.Messages);
    }

    [Fact]
    public async Task GetHistoryByPatientAndDoctorAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetHistoryByPatientAndDoctorAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u3", UserName = "u3", FirstName = "D", LastName = "L" });
        context.Users.Add(new ApplicationUser { Id = "u4", UserName = "u4", FirstName = "P", LastName = "L" });
        context.Specializations.Add(new Specialization { Id = 1, NameRus = "Spec" });
        context.Doctors.Add(new Doctor { Id = 2, UserId = "u3", SpecializationId = 1, LicenseNumber = "L", Education = "E" });
        context.Patients.Add(new Patient { Id = 2, UserId = "u4" });
        context.Consultations.Add(new Consultation { Id = 3, AppointmentId = 3, DoctorId = 2, PatientId = 2 });
        await context.SaveChangesAsync();

        var repo = new ConsultationRepository(context);
        var byPatient = await repo.GetHistoryByPatientAsync(2, 1, 10);
        var byDoctor = await repo.GetHistoryByDoctorAsync(2, 1, 10);

        Assert.Single(byPatient.Items);
        Assert.Single(byDoctor.Items);
    }

    [Fact]
    public async Task CreateStartEndUpdateNotesTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateStartEndUpdateNotesTest));
        var repo = new ConsultationRepository(context);
        await repo.CreateAsync(new Consultation { Id = 4, AppointmentId = 4, DoctorId = 3, PatientId = 3 });
        await repo.StartAsync(4);
        await repo.UpdateNotesAsync(4, "notes", "diag", "rec");
        await repo.EndAsync(4);

        var updated = await repo.GetByIdAsync(4);
        Assert.Equal(ConsultationStatus.Completed, updated.Status);
    }
}
