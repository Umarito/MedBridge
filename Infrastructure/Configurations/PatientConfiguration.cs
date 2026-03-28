
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        // Primary Key
        builder.HasKey(p => p.Id);

        // Required Properties
        builder.Property(p => p.UserId)
            .IsRequired()
            .HasMaxLength(450);

        // Optional Properties
        builder.Property(p => p.Allergies)
            .HasMaxLength(1000);

        builder.Property(p => p.ChronicDiseases)
            .HasMaxLength(1000);

        builder.Property(p => p.EmergencyContactName)
            .HasMaxLength(200);

        builder.Property(p => p.EmergencyContactPhone)
            .HasMaxLength(20);

        // Measurements
        builder.Property(p => p.Height)
            .HasColumnType("decimal(5,2)");

        builder.Property(p => p.Weight)
            .HasColumnType("decimal(5,2)");

        // Defaults
        builder.Property(p => p.IsMigrantFamilyMember)
            .HasDefaultValue(false);

        // Relationships
        // Many-to-One with User
        builder.HasOne(p => p.User)
            .WithMany(u => u.Patients)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Appointments
        builder.HasMany(p => p.Appointments)
            .WithOne(a => a.Patient)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Consultations
        builder.HasMany(p => p.Consultations)
            .WithOne(c => c.Patient)
            .HasForeignKey(c => c.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with MedicalRecords
        builder.HasMany(p => p.MedicalRecords)
            .WithOne(mr => mr.Patient)
            .HasForeignKey(mr => mr.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Diagnoses
        builder.HasMany(p => p.Diagnoses)
            .WithOne(d => d.Patient)
            .HasForeignKey(d => d.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Reviews
        builder.HasMany(p => p.Reviews)
            .WithOne(r => r.Patient)
            .HasForeignKey(r => r.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with FamilyMembers
        builder.HasMany(p => p.FamilyMembers)
            .WithOne() // No navigation back
            .OnDelete(DeleteBehavior.Cascade);
    }
}
