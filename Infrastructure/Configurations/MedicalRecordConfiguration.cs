
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class MedicalRecordConfiguration : IEntityTypeConfiguration<MedicalRecord>
{
    public void Configure(EntityTypeBuilder<MedicalRecord> builder)
    {
        // Primary Key
        builder.HasKey(mr => mr.Id);

        // Required Properties
        builder.Property(mr => mr.PatientId)
            .IsRequired();

        builder.Property(mr => mr.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(mr => mr.Type)
            .IsRequired();

        builder.Property(mr => mr.RecordDate)
            .IsRequired();

        // Optional Properties
        builder.Property(mr => mr.Description)
            .HasMaxLength(1000);

        builder.Property(mr => mr.FileUrl)
            .HasMaxLength(500);

        builder.Property(mr => mr.MimeType)
            .HasMaxLength(100);

        // Defaults
        builder.Property(mr => mr.IsSharedWithDoctor)
            .HasDefaultValue(false);

        // Relationships
        // Many-to-One with Patient
        builder.HasOne(mr => mr.Patient)
            .WithMany(p => p.MedicalRecords)
            .HasForeignKey(mr => mr.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Doctor
        builder.HasOne(mr => mr.Doctor)
            .WithMany(d => d.MedicalRecords)
            .HasForeignKey(mr => mr.DoctorId)
            .OnDelete(DeleteBehavior.SetNull);

        // Many-to-One with Consultation
        builder.HasOne(mr => mr.Consultation)
            .WithMany() // No navigation back
            .HasForeignKey(mr => mr.ConsultationId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
