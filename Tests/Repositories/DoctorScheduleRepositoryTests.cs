using Xunit;

public class DoctorScheduleRepositoryTests
{
    [Fact]
    public async Task GetByDoctorIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByDoctorIdAsyncTest));
        context.DoctorSchedules.Add(new DoctorSchedule { Id = 1, DoctorId = 1, DayOfWeek = DayOfWeek.Monday });
        await context.SaveChangesAsync();

        var repo = new DoctorScheduleRepository(context);
        var res = await repo.GetByDoctorIdAsync(1);

        Assert.Single(res);
    }

    [Fact]
    public async Task GetByDoctorAndDayAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByDoctorAndDayAsyncTest));
        context.DoctorSchedules.Add(new DoctorSchedule { Id = 2, DoctorId = 2, DayOfWeek = DayOfWeek.Tuesday });
        await context.SaveChangesAsync();

        var repo = new DoctorScheduleRepository(context);
        var res = await repo.GetByDoctorAndDayAsync(2, DayOfWeek.Tuesday);

        Assert.NotNull(res);
    }

    [Fact]
    public async Task UpsertAndDeleteAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(UpsertAndDeleteAsyncTest));
        var repo = new DoctorScheduleRepository(context);

        var schedule = new DoctorSchedule { Id = 3, DoctorId = 3, DayOfWeek = DayOfWeek.Wednesday, StartTime = TimeSpan.FromHours(9), EndTime = TimeSpan.FromHours(10) };
        await repo.UpsertAsync(schedule);

        schedule.EndTime = TimeSpan.FromHours(11);
        await repo.UpsertAsync(schedule);

        await repo.DeleteAsync(schedule.Id);
        Assert.Empty(context.DoctorSchedules);
    }
}
