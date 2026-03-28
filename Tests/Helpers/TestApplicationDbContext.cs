using System;
using Microsoft.EntityFrameworkCore;

internal static class TestAppDbContextFactory
{
    public static ApplicationDbContext CreateContext(string databaseName)
    {
        var uniqueName = $"{databaseName}_{Guid.NewGuid()}";
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(uniqueName)
            .Options;

        return new ApplicationDbContext(options);
    }
}
