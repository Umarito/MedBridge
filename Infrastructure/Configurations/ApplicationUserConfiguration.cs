
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        // Primary Key
        builder.HasKey(u => u.Id);

        // Required Properties
        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);

        // Optional Properties
        builder.Property(u => u.MiddleName)
            .HasMaxLength(100);

        builder.Property(u => u.AvatarUrl)
            .HasMaxLength(500);

        // Enums and Defaults
        builder.Property(u => u.Gender)
            .IsRequired();

        builder.Property(u => u.Role)
            .IsRequired();

        builder.Property(u => u.Language)
            .IsRequired()
            .HasDefaultValue(Language.Russian);

        builder.Property(u => u.IsActive)
            .HasDefaultValue(true);

        builder.Property(u => u.IsPhoneVerified)
            .HasDefaultValue(false);

        // Relationships
        // One-to-One with Doctor
        builder.HasOne(u => u.Doctor)
            .WithOne(d => d.User)
            .HasForeignKey<Doctor>(d => d.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Patient
        builder.HasMany(u => u.Patients)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);



        // One-to-Many with Appointments
        builder.HasMany(u => u.Appointments)
            .WithOne() // No navigation back
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Consultations
        builder.HasMany(u => u.Consultations)
            .WithOne() // No navigation back
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Messages
        builder.HasMany(u => u.Messages)
            .WithOne(m => m.Sender)
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Reviews
        builder.HasMany(u => u.Reviews)
            .WithOne() // No navigation back
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Payments
        builder.HasMany(u => u.Payments)
            .WithOne(p => p.Payer)
            .HasForeignKey(p => p.PayerId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Notifications
        builder.HasMany(u => u.Notifications)
            .WithOne(n => n.User)
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
