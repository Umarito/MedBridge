
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        // Primary Key
        builder.HasKey(d => d.Id);

        // Required Properties
        builder.Property(d => d.UserId)
            .IsRequired()
            .HasMaxLength(450); // Identity User Id length

        builder.Property(d => d.SpecializationId)
            .IsRequired();

        builder.Property(d => d.LicenseNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(d => d.Education)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(d => d.ConsultationPrice)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        // Optional Properties
        builder.Property(d => d.About)
            .HasMaxLength(2000);

        // Defaults
        builder.Property(d => d.ExperienceYears)
            .HasDefaultValue(0);

        builder.Property(d => d.IsAvailableOnline)
            .HasDefaultValue(true);

        builder.Property(d => d.IsVerified)
            .HasDefaultValue(false);

        builder.Property(d => d.Rating)
            .HasDefaultValue(0.0m)
            .HasColumnType("decimal(3,2)");

        builder.Property(d => d.TotalReviews)
            .HasDefaultValue(0);

        builder.Property(d => d.TotalConsultations)
            .HasDefaultValue(0);

        // Relationships
        // One-to-One with User
        builder.HasOne(d => d.User)
            .WithOne(u => u.Doctor)
            .HasForeignKey<Doctor>(d => d.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Specialization
        builder.HasOne(d => d.Specialization)
            .WithMany(s => s.Doctors)
            .HasForeignKey(d => d.SpecializationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Clinic
        builder.HasOne(d => d.Clinic)
            .WithMany(c => c.Doctors)
            .HasForeignKey(d => d.ClinicId)
            .OnDelete(DeleteBehavior.SetNull);

        // One-to-Many with DoctorSchedules
        builder.HasMany(d => d.DoctorSchedules)
            .WithOne(ds => ds.Doctor)
            .HasForeignKey(ds => ds.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Appointments
        builder.HasMany(d => d.Appointments)
            .WithOne(a => a.Doctor)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Consultations
        builder.HasMany(d => d.Consultations)
            .WithOne(c => c.Doctor)
            .HasForeignKey(c => c.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Prescriptions
        builder.HasMany(d => d.Prescriptions)
            .WithOne(p => p.Doctor)
            .HasForeignKey(p => p.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with MedicalRecords
        builder.HasMany(d => d.MedicalRecords)
            .WithOne(mr => mr.Doctor)
            .HasForeignKey(mr => mr.DoctorId)
            .OnDelete(DeleteBehavior.SetNull);

        // One-to-Many with Diagnoses
        builder.HasMany(d => d.Diagnoses)
            .WithOne(dg => dg.Doctor)
            .HasForeignKey(dg => dg.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Reviews
        builder.HasMany(d => d.Reviews)
            .WithOne(r => r.Doctor)
            .HasForeignKey(r => r.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
