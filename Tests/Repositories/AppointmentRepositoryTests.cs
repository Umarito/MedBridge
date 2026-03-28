using Xunit;

public class AppointmentRepositoryTests
{
    [Fact]
    public async Task GetByIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByIdAsyncTest));
        context.Appointments.Add(new Appointment { Id = 1, PatientId = 1, DoctorId = 1, ScheduledAt = DateTime.UtcNow, Price = 10 });
        await context.SaveChangesAsync();

        var repo = new AppointmentRepository(context);
        var res = await repo.GetByIdAsync(1);

        Assert.NotNull(res);
    }

    [Fact]
    public async Task GetWithDetailsAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetWithDetailsAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u1", UserName = "u1", FirstName = "A", LastName = "B" });
        context.Users.Add(new ApplicationUser { Id = "u2", UserName = "u2", FirstName = "P", LastName = "Q" });
        context.Doctors.Add(new Doctor { Id = 1, UserId = "u1", SpecializationId = 1, LicenseNumber = "L", Education = "E" });
        context.Patients.Add(new Patient { Id = 1, UserId = "u2" });
        context.Specializations.Add(new Specialization { Id = 1, NameRus = "Spec" });
        context.Appointments.Add(new Appointment { Id = 2, PatientId = 1, DoctorId = 1, ScheduledAt = DateTime.UtcNow, Price = 10 });
        await context.SaveChangesAsync();

        var repo = new AppointmentRepository(context);
        var res = await repo.GetWithDetailsAsync(2);

        Assert.NotNull(res);
        Assert.Equal("A", res.DoctorFirstName);
    }

    [Fact]
    public async Task GetByPatientAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByPatientAsyncTest));
        context.Appointments.Add(new Appointment { Id = 3, PatientId = 2, DoctorId = 1, ScheduledAt = DateTime.UtcNow, Price = 10, Status = AppointmentStatus.Pending });
        await context.SaveChangesAsync();

        var repo = new AppointmentRepository(context);
        var res = await repo.GetByPatientAsync(2, AppointmentStatus.Pending, 1, 10);

        Assert.Single(res.Items);
    }

    [Fact]
    public async Task GetByDoctorAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByDoctorAsyncTest));
        context.Appointments.Add(new Appointment { Id = 4, PatientId = 2, DoctorId = 2, ScheduledAt = DateTime.UtcNow.Date.AddHours(10), Price = 10 });
        await context.SaveChangesAsync();

        var repo = new AppointmentRepository(context);
        var res = await repo.GetByDoctorAsync(2, DateTime.UtcNow);

        Assert.Single(res);
    }

    [Fact]
    public async Task UpdateStatusCancelHasConflictAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(UpdateStatusCancelHasConflictAsyncTest));
        var time = DateTime.UtcNow;
        context.Appointments.Add(new Appointment { Id = 5, PatientId = 2, DoctorId = 3, ScheduledAt = time, Price = 10, Status = AppointmentStatus.Pending });
        await context.SaveChangesAsync();

        var repo = new AppointmentRepository(context);
        await repo.UpdateStatusAsync(5, AppointmentStatus.Confirmed);
        await repo.CancelAsync(5, "reason");
        var conflict = await repo.HasConflictAsync(3, time);

        var updated = await repo.GetByIdAsync(5);
        Assert.Equal(AppointmentStatus.Cancelled, updated.Status);
        Assert.False(conflict);
    }

    [Fact]
    public async Task GetUpcomingByPatientAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetUpcomingByPatientAsyncTest));
        context.Appointments.Add(new Appointment { Id = 6, PatientId = 3, DoctorId = 3, ScheduledAt = DateTime.UtcNow.AddDays(1), Price = 10, Status = AppointmentStatus.Pending });
        await context.SaveChangesAsync();

        var repo = new AppointmentRepository(context);
        var res = await repo.GetUpcomingByPatientAsync(3);

        Assert.Single(res);
    }

    [Fact]
    public async Task CreateAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateAsyncTest));
        var repo = new AppointmentRepository(context);
        await repo.CreateAsync(new Appointment { Id = 7, PatientId = 4, DoctorId = 4, ScheduledAt = DateTime.UtcNow, Price = 10 });
        Assert.Equal(1, context.Appointments.Count());
    }
}
