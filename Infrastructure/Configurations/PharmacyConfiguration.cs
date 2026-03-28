
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PharmacyConfiguration : IEntityTypeConfiguration<Pharmacy>
{
    public void Configure(EntityTypeBuilder<Pharmacy> builder)
    {
        // Primary Key
        builder.HasKey(p => p.Id);

        // Required Properties
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Address)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(p => p.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        // Optional Properties
        builder.Property(p => p.WorkingHours)
            .HasMaxLength(200);

        // Coordinates
        builder.Property(p => p.Latitude)
            .HasColumnType("decimal(10,8)");

        builder.Property(p => p.Longitude)
            .HasColumnType("decimal(11,8)");

        // Defaults
        builder.Property(p => p.IsActive)
            .HasDefaultValue(true);

        builder.Property(p => p.IsVerified)
            .HasDefaultValue(false);

        // Relationships
        // Many-to-Many with Drugs via PharmacyDrug
        builder.HasMany(p => p.PharmacyDrugs)
            .WithOne(pd => pd.Pharmacy)
            .HasForeignKey(pd => pd.PharmacyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
