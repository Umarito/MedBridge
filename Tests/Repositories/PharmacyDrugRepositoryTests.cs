using Xunit;

public class PharmacyDrugRepositoryTests
{
    [Fact]
    public async Task GetAvailableByDrugAndCityTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetAvailableByDrugAndCityTest));
        context.Pharmacies.Add(new Pharmacy { Id = 1, Name = "P", Address = "A", City = "C", PhoneNumber = "1", IsActive = true });
        context.Set<Drug>().Add(new Drug { Id = 1, Name = "D", Category = DrugCategory.Analgesic, Form = DrugForm.Tablet });
        context.PharmacyDrugs.Add(new PharmacyDrug { Id = 1, PharmacyId = 1, DrugId = 1, Price = 10, IsAvailable = true, LastUpdatedAt = DateTime.UtcNow });
        await context.SaveChangesAsync();

        var repo = new PharmacyDrugRepository(context);
        var byDrug = await repo.GetAvailableByDrugAsync(1);
        var byCity = await repo.GetAvailableInCityAsync(1, "C");

        Assert.Single(byDrug);
        Assert.Single(byCity);
    }

    [Fact]
    public async Task GetByPharmacyAndUpdateAvailabilityTest()
    {
        await using var context = TestAppDbContextFactory.CreateContext(nameof(GetByPharmacyAndUpdateAvailabilityTest));
        context.Pharmacies.Add(new Pharmacy { Id = 2, Name = "P", Address = "A", City = "C", PhoneNumber = "1", IsActive = true });
        context.Set<Drug>().Add(new Drug { Id = 2, Name = "D", Category = DrugCategory.Analgesic, Form = DrugForm.Tablet });
        await context.SaveChangesAsync();

        var repo = new PharmacyDrugRepository(context);
        await repo.UpdateAvailabilityAsync(2, 2, true, 20);
        var byPharmacy = await repo.GetByPharmacyIdAsync(2);

        Assert.Single(byPharmacy);
    }
}
