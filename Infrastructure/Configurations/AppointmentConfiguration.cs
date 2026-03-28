
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        // Primary Key
        builder.HasKey(a => a.Id);

        // Required Properties
        builder.Property(a => a.PatientId)
            .IsRequired();

        builder.Property(a => a.DoctorId)
            .IsRequired();

        builder.Property(a => a.ScheduledAt)
            .IsRequired();

        builder.Property(a => a.Type)
            .IsRequired();

        builder.Property(a => a.Price)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        // Optional Properties
        builder.Property(a => a.Reason)
            .HasMaxLength(500);

        builder.Property(a => a.Notes)
            .HasMaxLength(1000);

        builder.Property(a => a.CancellationReason)
            .HasMaxLength(500);

        // Defaults
        builder.Property(a => a.Status)
            .HasDefaultValue(AppointmentStatus.Pending);

        // Relationships
        // Many-to-One with Patient
        builder.HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Doctor
        builder.HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Clinic
        builder.HasOne(a => a.Clinic)
            .WithMany(c => c.Appointments)
            .HasForeignKey(a => a.ClinicId)
            .OnDelete(DeleteBehavior.SetNull);

        // Many-to-One with FamilyMember
        builder.HasOne(a => a.FamilyMember)
            .WithMany(fm => fm.Appointments)
            .HasForeignKey(a => a.FamilyMemberId)
            .OnDelete(DeleteBehavior.SetNull);

        // One-to-One with Consultation
        builder.HasOne(a => a.Consultation)
            .WithOne(c => c.Appointment)
            .HasForeignKey<Consultation>(c => c.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-One with Payment
        builder.HasOne(a => a.Payment)
            .WithOne(p => p.Appointment)
            .HasForeignKey<Payment>(p => p.ReferenceId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
