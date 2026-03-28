
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
{
    public void Configure(EntityTypeBuilder<Prescription> builder)
    {
        // Primary Key
        builder.HasKey(p => p.Id);

        // Required Properties
        builder.Property(p => p.ConsultationId)
            .IsRequired();

        builder.Property(p => p.DoctorId)
            .IsRequired();

        builder.Property(p => p.PatientId)
            .IsRequired();

        builder.Property(p => p.IssuedAt)
            .IsRequired();

        builder.Property(p => p.ExpiresAt)
            .IsRequired();

        // Optional Properties
        builder.Property(p => p.Notes)
            .HasMaxLength(1000);

        builder.Property(p => p.QrCode)
            .HasMaxLength(500);

        // Defaults
        builder.Property(p => p.Status)
            .HasDefaultValue(PrescriptionStatus.Active);

        // Relationships
        // One-to-One with Consultation
        builder.HasOne(p => p.Consultation)
            .WithOne(c => c.Prescription)
            .HasForeignKey<Prescription>(p => p.ConsultationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Doctor
        builder.HasOne(p => p.Doctor)
            .WithMany(d => d.Prescriptions)
            .HasForeignKey(p => p.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Patient
        builder.HasOne(p => p.Patient)
            .WithMany() // No navigation back
            .HasForeignKey(p => p.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with PrescriptionItems
        builder.HasMany(p => p.PrescriptionItems)
            .WithOne(pi => pi.Prescription)
            .HasForeignKey(pi => pi.PrescriptionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
