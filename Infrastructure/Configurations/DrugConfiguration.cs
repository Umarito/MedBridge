
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class DrugConfiguration : IEntityTypeConfiguration<Drug>
{
    public void Configure(EntityTypeBuilder<Drug> builder)
    {
        // Primary Key
        builder.HasKey(d => d.Id);

        // Required Properties
        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(d => d.Category)
            .IsRequired();

        builder.Property(d => d.Form)
            .IsRequired();

        // Optional Properties
        builder.Property(d => d.GenericName)
            .HasMaxLength(200);

        builder.Property(d => d.Manufacturer)
            .HasMaxLength(200);

        builder.Property(d => d.Dosage)
            .HasMaxLength(100);

        builder.Property(d => d.ImageUrl)
            .HasMaxLength(500);

        // Defaults
        builder.Property(d => d.RequiresPrescription)
            .HasDefaultValue(false);

        // Relationships
        // One-to-Many with PrescriptionItems
        builder.HasMany(d => d.PrescriptionItems)
            .WithOne(pi => pi.Drug)
            .HasForeignKey(pi => pi.DrugId)
            .OnDelete(DeleteBehavior.SetNull);

        // Many-to-Many with Pharmacies via PharmacyDrug
        builder.HasMany(d => d.PharmacyDrugs)
            .WithOne(pd => pd.Drug)
            .HasForeignKey(pd => pd.DrugId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
