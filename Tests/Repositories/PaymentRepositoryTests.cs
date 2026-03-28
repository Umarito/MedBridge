using Xunit;

public class PaymentRepositoryTests
{
    [Fact]
    public async Task GetByIdAndReferenceTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByIdAndReferenceTest));
        context.Payments.Add(new Payment { Id = 1, PayerId = "u1", Amount = 10, Method = PaymentMethod.Card, ReferenceType = PaymentReferenceType.Appointment, ReferenceId = 1, Status = PaymentStatus.Pending });
        await context.SaveChangesAsync();

        var repo = new PaymentRepository(context);
        Assert.NotNull(await repo.GetByIdAsync(1));
        Assert.NotNull(await repo.GetByReferenceAsync(1, PaymentReferenceType.Appointment));
    }

    [Fact]
    public async Task GetByPayerCreateUpdateStatusTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByPayerCreateUpdateStatusTest));
        var repo = new PaymentRepository(context);
        await repo.CreateAsync(new Payment { Id = 2, PayerId = "u2", Amount = 10, Method = PaymentMethod.Card, ReferenceType = PaymentReferenceType.Appointment, ReferenceId = 2, Status = PaymentStatus.Pending });

        var paged = await repo.GetByPayerAsync("u2", 1, 10);
        await repo.UpdateStatusAsync(2, PaymentStatus.Completed, "ext");
        var updated = await repo.GetByIdAsync(2);

        Assert.Single(paged.Items);
        Assert.Equal(PaymentStatus.Completed, updated.Status);
    }

    [Fact]
    public async Task GetTotalsTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetTotalsTest));
        context.Appointments.Add(new Appointment { Id = 3, PatientId = 1, DoctorId = 1, ScheduledAt = DateTime.UtcNow, Price = 10 });
        context.Payments.Add(new Payment { Id = 3, PayerId = "u3", Amount = 50, Method = PaymentMethod.Card, ReferenceType = PaymentReferenceType.Appointment, ReferenceId = 3, Status = PaymentStatus.Completed });
        await context.SaveChangesAsync();

        var repo = new PaymentRepository(context);
        var spent = await repo.GetTotalSpentAsync(3);
        var revenue = await repo.GetRevenueByDoctorAsync(1, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1));

        Assert.Equal(50, spent);
        Assert.Equal(50, revenue);
    }
}
