
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class FamilyMemberConfiguration : IEntityTypeConfiguration<FamilyMember>
{
    public void Configure(EntityTypeBuilder<FamilyMember> builder)
    {
        // Primary Key
        builder.HasKey(fm => fm.Id);

        // Required Properties
        builder.Property(fm => fm.OwnerId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(fm => fm.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(fm => fm.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(fm => fm.Gender)
            .IsRequired();

        builder.Property(fm => fm.Relationship)
            .IsRequired();

        // Optional Properties
        builder.Property(fm => fm.PhoneNumber)
            .HasMaxLength(20);

        // Relationships
        // Many-to-One with Owner (ApplicationUser)
        builder.HasOne(fm => fm.Owner)
            .WithMany()
            .HasForeignKey(fm => fm.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-Many with Appointments
        builder.HasMany(fm => fm.Appointments)
            .WithOne(a => a.FamilyMember)
            .HasForeignKey(a => a.FamilyMemberId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
