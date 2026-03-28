
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PrescriptionItemConfiguration : IEntityTypeConfiguration<PrescriptionItem>
{
    public void Configure(EntityTypeBuilder<PrescriptionItem> builder)
    {
        // Primary Key
        builder.HasKey(pi => pi.Id);

        // Required Properties
        builder.Property(pi => pi.PrescriptionId)
            .IsRequired();

        builder.Property(pi => pi.DrugName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(pi => pi.Dosage)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(pi => pi.Frequency)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(pi => pi.DurationDays)
            .IsRequired();

        // Optional Properties
        builder.Property(pi => pi.Instructions)
            .HasMaxLength(500);

        // Defaults
        builder.Property(pi => pi.Quantity)
            .HasDefaultValue(1);

        // Relationships
        // Many-to-One with Prescription
        builder.HasOne(pi => pi.Prescription)
            .WithMany(p => p.PrescriptionItems)
            .HasForeignKey(pi => pi.PrescriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Drug
        builder.HasOne(pi => pi.Drug)
            .WithMany(d => d.PrescriptionItems)
            .HasForeignKey(pi => pi.DrugId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
