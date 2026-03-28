using Xunit;

public class MessageRepositoryTests
{
    [Fact]
    public async Task GetByConsultationIdAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByConsultationIdAsyncTest));
        context.Messages.Add(new Message { Id = 1, ConsultationId = 1, SenderId = "u1", SenderRole = UserRole.Patient, Content = "Hi", SentAt = DateTime.UtcNow });
        await context.SaveChangesAsync();

        var repo = new MessageRepository(context);
        var res = await repo.GetByConsultationIdAsync(1, 1, 10);

        Assert.Single(res.Items);
    }

    [Fact]
    public async Task GetLatestAsyncTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetLatestAsyncTest));
        context.Messages.Add(new Message { Id = 2, ConsultationId = 2, SenderId = "u1", SenderRole = UserRole.Patient, Content = "Hi", SentAt = DateTime.UtcNow });
        await context.SaveChangesAsync();

        var repo = new MessageRepository(context);
        var res = await repo.GetLatestAsync(2, 1);

        Assert.Single(res);
    }

    [Fact]
    public async Task CreateMarkAsReadGetUnreadCountTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateMarkAsReadGetUnreadCountTest));
        var repo = new MessageRepository(context);
        await repo.CreateAsync(new Message { Id = 3, ConsultationId = 3, SenderId = "u1", SenderRole = UserRole.Patient, Content = "Hi", SentAt = DateTime.UtcNow, IsRead = false });

        var count1 = await repo.GetUnreadCountAsync(3, "u2");
        await repo.MarkAsReadAsync(3, "u2");
        var count2 = await repo.GetUnreadCountAsync(3, "u2");

        Assert.Equal(1, count1);
        Assert.Equal(0, count2);
    }
}
