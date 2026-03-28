
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        // Primary Key
        builder.HasKey(p => p.Id);

        // Required Properties
        builder.Property(p => p.PayerId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(p => p.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.Method)
            .IsRequired();

        builder.Property(p => p.ReferenceType)
            .IsRequired();

        builder.Property(p => p.ReferenceId)
            .IsRequired();

        // Optional Properties
        builder.Property(p => p.ExternalTransactionId)
            .HasMaxLength(100);

        builder.Property(p => p.FailureReason)
            .HasMaxLength(500);

        // Defaults
        builder.Property(p => p.Currency)
            .HasDefaultValue("TJS")
            .HasMaxLength(3);

        builder.Property(p => p.Status)
            .HasDefaultValue(PaymentStatus.Pending);

        // Relationships
        // Many-to-One with Payer
        builder.HasOne(p => p.Payer)
            .WithMany(u => u.Payments)
            .HasForeignKey(p => p.PayerId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-One with Appointment (if ReferenceType is Appointment)
        builder.HasOne(p => p.Appointment)
            .WithOne(a => a.Payment)
            .HasForeignKey<Payment>(p => p.ReferenceId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
