
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class DiagnosisConfiguration : IEntityTypeConfiguration<Diagnosis>
{
    public void Configure(EntityTypeBuilder<Diagnosis> builder)
    {
        // Primary Key
        builder.HasKey(d => d.Id);

        // Required Properties
        builder.Property(d => d.PatientId)
            .IsRequired();

        builder.Property(d => d.DoctorId)
            .IsRequired();

        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(d => d.DiagnosedAt)
            .IsRequired();

        // Optional Properties
        builder.Property(d => d.IcdCode)
            .HasMaxLength(10);

        builder.Property(d => d.Description)
            .HasMaxLength(1000);

        // Defaults
        builder.Property(d => d.Status)
            .HasDefaultValue(DiagnosisStatus.Active);

        // Relationships
        // Many-to-One with Patient
        builder.HasOne(d => d.Patient)
            .WithMany(p => p.Diagnoses)
            .HasForeignKey(d => d.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Consultation
        builder.HasOne(d => d.Consultation)
            .WithMany() // No navigation back
            .HasForeignKey(d => d.ConsultationId)
            .OnDelete(DeleteBehavior.SetNull);

        // Many-to-One with Doctor
        builder.HasOne(d => d.Doctor)
            .WithMany(d => d.Diagnoses)
            .HasForeignKey(d => d.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
