
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PharmacyDrugConfiguration : IEntityTypeConfiguration<PharmacyDrug>
{
    public void Configure(EntityTypeBuilder<PharmacyDrug> builder)
    {
        // Primary Key
        builder.HasKey(pd => pd.Id);

        // Required Properties
        builder.Property(pd => pd.PharmacyId)
            .IsRequired();

        builder.Property(pd => pd.DrugId)
            .IsRequired();

        builder.Property(pd => pd.Price)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(pd => pd.LastUpdatedAt)
            .IsRequired();

        // Optional Properties
        // StockQuantity is int?, no max

        // Defaults
        builder.Property(pd => pd.IsAvailable)
            .HasDefaultValue(true);

        // Relationships
        // Many-to-One with Pharmacy
        builder.HasOne(pd => pd.Pharmacy)
            .WithMany(p => p.PharmacyDrugs)
            .HasForeignKey(pd => pd.PharmacyId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Drug
        builder.HasOne(pd => pd.Drug)
            .WithMany(d => d.PharmacyDrugs)
            .HasForeignKey(pd => pd.DrugId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
