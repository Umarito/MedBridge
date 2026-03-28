using Xunit;

public class PharmacyRepositoryTests
{
    [Fact]
    public async Task GetByIdAndCityTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByIdAndCityTest));
        context.Pharmacies.Add(new Pharmacy { Id = 1, Name = "P", Address = "A", City = "C", PhoneNumber = "1", IsActive = true, Latitude = 10, Longitude = 10 });
        await context.SaveChangesAsync();

        var repo = new PharmacyRepository(context);
        Assert.NotNull(await repo.GetByIdAsync(1));
        var byCity = await repo.GetByCityAsync("C");
        Assert.Single(byCity);
    }

    [Fact]
    public async Task GetNearbyCreateUpdateTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetNearbyCreateUpdateTest));
        var repo = new PharmacyRepository(context);
        await repo.CreateAsync(new Pharmacy { Id = 2, Name = "P", Address = "A", City = "C", PhoneNumber = "1", IsActive = true, Latitude = 10, Longitude = 10 });

        var nearby = await repo.GetNearbyAsync(10, 10, 5);
        var pharmacy = await repo.GetByIdAsync(2);
        pharmacy.Name = "Updated";
        await repo.UpdateAsync(pharmacy);

        Assert.Single(nearby);
    }
}
