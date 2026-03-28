using Xunit;

public class NotificationRepositoryTests
{
    [Fact]
    public async Task GetByUserAndUnreadTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByUserAndUnreadTest));
        context.Notifications.Add(new Notification { Id = 1, UserId = "u1", Title = "T", Body = "B", Type = NotificationType.AppointmentReminder, IsRead = false });
        await context.SaveChangesAsync();

        var repo = new NotificationRepository(context);
        var paged = await repo.GetByUserAsync("u1", 1, 10);
        var unread = await repo.GetUnreadCountAsync("u1");

        Assert.Single(paged.Items);
        Assert.Equal(1, unread);
    }

    [Fact]
    public async Task CreateRangeMarkAsReadTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(CreateRangeMarkAsReadTest));
        var repo = new NotificationRepository(context);
        await repo.CreateAsync(new Notification { Id = 2, UserId = "u2", Title = "T", Body = "B", Type = NotificationType.NewMessage, IsRead = false });
        await repo.CreateRangeAsync(new[] { new Notification { Id = 3, UserId = "u2", Title = "T", Body = "B", Type = NotificationType.NewMessage, IsRead = false } });

        await repo.MarkAsReadAsync(2);
        await repo.MarkAllAsReadAsync("u2");

        var unread = await repo.GetUnreadCountAsync("u2");
        Assert.Equal(0, unread);
    }
}
