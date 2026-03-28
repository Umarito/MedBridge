
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
{
    public void Configure(EntityTypeBuilder<Clinic> builder)
    {
        // Primary Key
        builder.HasKey(c => c.Id);

        // Required Properties
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Address)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(c => c.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.City)
            .IsRequired()
            .HasMaxLength(100);

        // Optional Properties
        builder.Property(c => c.Email)
            .HasMaxLength(200);

        builder.Property(c => c.Description)
            .HasMaxLength(1000);

        builder.Property(c => c.LogoUrl)
            .HasMaxLength(500);

        // Coordinates
        builder.Property(c => c.Latitude)
            .HasColumnType("decimal(10,8)");

        builder.Property(c => c.Longitude)
            .HasColumnType("decimal(11,8)");

        // Defaults
        builder.Property(c => c.IsVerified)
            .HasDefaultValue(false);

        builder.Property(c => c.IsActive)
            .HasDefaultValue(true);

        // Relationships
        // One-to-Many with Doctors
        builder.HasMany(c => c.Doctors)
            .WithOne(d => d.Clinic)
            .HasForeignKey(d => d.ClinicId)
            .OnDelete(DeleteBehavior.SetNull);

        // One-to-Many with Appointments
        builder.HasMany(c => c.Appointments)
            .WithOne(a => a.Clinic)
            .HasForeignKey(a => a.ClinicId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
