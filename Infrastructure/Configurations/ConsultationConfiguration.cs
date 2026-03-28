
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ConsultationConfiguration : IEntityTypeConfiguration<Consultation>
{
    public void Configure(EntityTypeBuilder<Consultation> builder)
    {
        // Primary Key
        builder.HasKey(c => c.Id);

        // Required Properties
        builder.Property(c => c.AppointmentId)
            .IsRequired();

        builder.Property(c => c.DoctorId)
            .IsRequired();

        builder.Property(c => c.PatientId)
            .IsRequired();

        // Optional Properties
        builder.Property(c => c.DoctorNotes)
            .HasMaxLength(2000);

        builder.Property(c => c.Diagnosis)
            .HasMaxLength(1000);

        builder.Property(c => c.Recommendations)
            .HasMaxLength(2000);

        builder.Property(c => c.VideoRoomId)
            .HasMaxLength(100);

        // Defaults
        builder.Property(c => c.Status)
            .HasDefaultValue(ConsultationStatus.Waiting);

        // Relationships
        // One-to-One with Appointment
        builder.HasOne(c => c.Appointment)
            .WithOne(a => a.Consultation)
            .HasForeignKey<Consultation>(c => c.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Doctor
        builder.HasOne(c => c.Doctor)
            .WithMany(d => d.Consultations)
            .HasForeignKey(c => c.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Patient
        builder.HasOne(c => c.Patient)
            .WithMany(p => p.Consultations)
            .HasForeignKey(c => c.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Messages
        builder.HasMany(c => c.Messages)
            .WithOne(m => m.Consultation)
            .HasForeignKey(m => m.ConsultationId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-One with Prescription
        builder.HasOne(c => c.Prescription)
            .WithOne(p => p.Consultation)
            .HasForeignKey<Prescription>(p => p.ConsultationId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-One with Review
        builder.HasOne(c => c.Review)
            .WithOne(r => r.Consultation)
            .HasForeignKey<Review>(r => r.ConsultationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
