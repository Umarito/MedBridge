
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class SpecializationConfiguration : IEntityTypeConfiguration<Specialization>
{
    public void Configure(EntityTypeBuilder<Specialization> builder)
    {
        // Primary Key
        builder.HasKey(s => s.Id);

        // Required Properties
        builder.Property(s => s.NameRus)
            .IsRequired()
            .HasMaxLength(200);

        // Optional Properties
        builder.Property(s => s.NameTj)
            .HasMaxLength(200);

        builder.Property(s => s.NameUz)
            .HasMaxLength(200);

        builder.Property(s => s.IconUrl)
            .HasMaxLength(500);

        // Defaults
        builder.Property(s => s.IsActive)
            .HasDefaultValue(true);

        // Relationships
        // One-to-Many with Doctors
        builder.HasMany(s => s.Doctors)
            .WithOne(d => d.Specialization)
            .HasForeignKey(d => d.SpecializationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
