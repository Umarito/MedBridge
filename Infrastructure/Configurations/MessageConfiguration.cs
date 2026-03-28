
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        // Primary Key
        builder.HasKey(m => m.Id);

        // Required Properties
        builder.Property(m => m.ConsultationId)
            .IsRequired();

        builder.Property(m => m.SenderId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(m => m.SenderRole)
            .IsRequired();

        builder.Property(m => m.Content)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(m => m.SentAt)
            .IsRequired();

        // Optional Properties
        builder.Property(m => m.AttachmentUrl)
            .HasMaxLength(500);

        // Defaults
        builder.Property(m => m.Type)
            .HasDefaultValue(MessageType.Text);

        builder.Property(m => m.IsRead)
            .HasDefaultValue(false);

        // Relationships
        // Many-to-One with Consultation
        builder.HasOne(m => m.Consultation)
            .WithMany(c => c.Messages)
            .HasForeignKey(m => m.ConsultationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Many-to-One with Sender (ApplicationUser)
        builder.HasOne(m => m.Sender)
            .WithMany(u => u.Messages)
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
