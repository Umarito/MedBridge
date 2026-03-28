
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        // Primary Key
        builder.HasKey(r => r.Id);

        // Required Properties
        builder.Property(r => r.DoctorId)
            .IsRequired();

        builder.Property(r => r.PatientId)
            .IsRequired();

        builder.Property(r => r.ConsultationId)
            .IsRequired();

        builder.Property(r => r.Rating)
            .IsRequired();

        // Optional Properties
        builder.Property(r => r.Comment)
            .HasMaxLength(1000);

        // Defaults
        builder.Property(r => r.IsAnonymous)
            .HasDefaultValue(false);

        builder.Property(r => r.IsModerated)
            .HasDefaultValue(false);

        // Relationships
        // Many-to-One with Doctor
        builder.HasOne(r => r.Doctor)
            .WithMany(d => d.Reviews)
            .HasForeignKey(r => r.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Patient
        builder.HasOne(r => r.Patient)
            .WithMany(p => p.Reviews)
            .HasForeignKey(r => r.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Consultation
        builder.HasOne(r => r.Consultation)
            .WithOne(c => c.Review)
            .HasForeignKey<Review>(r => r.ConsultationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
