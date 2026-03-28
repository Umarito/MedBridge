
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
{
    public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
    {
        // Primary Key
        builder.HasKey(ds => ds.Id);

        // Required Properties
        builder.Property(ds => ds.DoctorId)
            .IsRequired();

        builder.Property(ds => ds.DayOfWeek)
            .IsRequired();

        builder.Property(ds => ds.StartTime)
            .IsRequired();

        builder.Property(ds => ds.EndTime)
            .IsRequired();

        // Defaults
        builder.Property(ds => ds.SlotDurationMinutes)
            .HasDefaultValue(30);

        builder.Property(ds => ds.IsActive)
            .HasDefaultValue(true);

        // Relationships
        // Many-to-One with Doctor
        builder.HasOne(ds => ds.Doctor)
            .WithMany(d => d.DoctorSchedules)
            .HasForeignKey(ds => ds.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
