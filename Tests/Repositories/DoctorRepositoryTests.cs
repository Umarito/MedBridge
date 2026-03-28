using Xunit;

public class DoctorRepositoryTests
{
    [Fact]
    public async Task GetByIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByIdAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u1", UserName = "u1", FirstName = "A", LastName = "B" });
        context.Doctors.Add(new Doctor { Id = 1, UserId = "u1", SpecializationId = 1, LicenseNumber = "L", Education = "E" });
        context.Specializations.Add(new Specialization { Id = 1, NameRus = "Spec" });
        await context.SaveChangesAsync();

        var repo = new DoctorRepository(context);
        var res = await repo.GetByIdAsync(1);

        Assert.NotNull(res);
    }

    [Fact]
    public async Task GetWithDetailsAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetWithDetailsAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u2", UserName = "u2", FirstName = "Doc", LastName = "One" });
        context.Specializations.Add(new Specialization { Id = 2, NameRus = "Spec" });
        context.Doctors.Add(new Doctor { Id = 2, UserId = "u2", SpecializationId = 2, LicenseNumber = "L", Education = "E" });
        await context.SaveChangesAsync();

        var repo = new DoctorRepository(context);
        var res = await repo.GetWithDetailsAsync(2);

        Assert.NotNull(res);
        Assert.Equal("Doc", res.FirstName);
    }

    [Fact]
    public async Task GetPagedAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetPagedAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u3", UserName = "u3", FirstName = "A", LastName = "B" });
        context.Specializations.Add(new Specialization { Id = 3, NameRus = "Spec" });
        context.Doctors.Add(new Doctor { Id = 3, UserId = "u3", SpecializationId = 3, LicenseNumber = "L", Education = "E" });
        await context.SaveChangesAsync();

        var repo = new DoctorRepository(context);
        var res = await repo.GetPagedAsync(new DoctorFilter { SpecializationId = 3 }, new PagedQuery { Page = 1, PageSize = 10 });

        Assert.Single(res.Items);
    }

    [Fact]
    public async Task GetByClinicIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByClinicIdAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u4", UserName = "u4", FirstName = "A", LastName = "B" });
        context.Clinics.Add(new Clinic { Id = 1, Name = "C", Address = "A", PhoneNumber = "1", City = "D" });
        context.Doctors.Add(new Doctor { Id = 4, UserId = "u4", SpecializationId = 1, ClinicId = 1, LicenseNumber = "L", Education = "E" });
        await context.SaveChangesAsync();

        var repo = new DoctorRepository(context);
        var res = await repo.GetByClinicIdAsync(1);

        Assert.Single(res);
    }

    [Fact]
    public async Task GetBySpecializationAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetBySpecializationAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u5", UserName = "u5", FirstName = "A", LastName = "B" });
        context.Specializations.Add(new Specialization { Id = 5, NameRus = "Spec" });
        context.Doctors.Add(new Doctor { Id = 5, UserId = "u5", SpecializationId = 5, LicenseNumber = "L", Education = "E" });
        await context.SaveChangesAsync();

        var repo = new DoctorRepository(context);
        var res = await repo.GetBySpecializationAsync(5);

        Assert.Single(res);
    }

    [Fact]
    public async Task CreateUpdateVerifyAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateUpdateVerifyAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u6", UserName = "u6", FirstName = "A", LastName = "B" });
        context.Specializations.Add(new Specialization { Id = 6, NameRus = "Spec" });
        await context.SaveChangesAsync();

        var repo = new DoctorRepository(context);
        var doctor = new Doctor { Id = 6, UserId = "u6", SpecializationId = 6, LicenseNumber = "L", Education = "E" };
        await repo.CreateAsync(doctor);

        doctor.Education = "Updated";
        await repo.UpdateAsync(doctor);
        await repo.VerifyAsync(6);

        var updated = await repo.GetByIdAsync(6);
        Assert.True(updated.IsVerified);
    }

    [Fact]
    public async Task UpdateRatingAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(UpdateRatingAsyncTest));
        context.Users.Add(new ApplicationUser { Id = "u7", UserName = "u7", FirstName = "A", LastName = "B" });
        context.Specializations.Add(new Specialization { Id = 7, NameRus = "Spec" });
        context.Doctors.Add(new Doctor { Id = 7, UserId = "u7", SpecializationId = 7, LicenseNumber = "L", Education = "E" });
        await context.SaveChangesAsync();

        var repo = new DoctorRepository(context);
        await repo.UpdateRatingAsync(7, 4.5m, 10);

        var updated = await repo.GetByIdAsync(7);
        Assert.Equal(4.5m, updated.Rating);
    }
}
