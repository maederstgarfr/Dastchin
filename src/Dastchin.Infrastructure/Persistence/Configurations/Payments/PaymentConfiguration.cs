
using Dastchin.Domain.Entities.Payments;
using Dastchin.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dastchin.Infrastructure.Persistence.Configurations.Payments;

/// <summary>
/// Configures the Payment aggregate mapping.
/// </summary>
public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");
        builder.HasKey(payment => payment.Id);

        builder.Property(payment => payment.OrderId).IsRequired();

        builder.Property(payment => payment.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(payment => payment.Provider)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(payment => payment.Authority)
            .HasMaxLength(200);

        builder.Property(payment => payment.TransactionId)
            .HasMaxLength(200);

        builder.Property(payment => payment.FailureReason)
            .HasMaxLength(1000);

        builder.Property(payment => payment.CreatedAt).IsRequired();
        builder.Property(payment => payment.CompletedAt);
        builder.Property(payment => payment.RefundedAt);

        builder.Ignore(payment => payment.DomainEvents);

        builder.OwnsOne(payment => payment.Amount, money =>
        {
            money.Property(value => value.Amount)
                .HasColumnName("Amount")
                .HasPrecision(18, 2)
                .IsRequired();
        });

        builder.Navigation(payment => payment.Amount).IsRequired();

        builder.HasOne<Order>()
            .WithMany()
            .HasForeignKey(payment => payment.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(payment => payment.OrderId);

        builder.HasIndex(payment => payment.TransactionId)
            .IsUnique()
            .HasFilter("\"TransactionId\" IS NOT NULL");
    }
}
