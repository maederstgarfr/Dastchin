
using Dastchin.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dastchin.Infrastructure.Persistence.Configurations.Orders;

/// <summary>
/// Configures the Order aggregate mapping.
/// </summary>
public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(order => order.Id);

        builder.Property(order => order.CustomerId).IsRequired();

        builder.Property(order => order.OrderNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(order => order.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(order => order.CreatedAt).IsRequired();
        builder.Property(order => order.PaidAt);
        builder.Property(order => order.UpdatedAt);

        builder.Ignore(order => order.DomainEvents);

        builder.OwnsOne(order => order.TotalAmount, money =>
        {
            money.Property(value => value.Amount)
                .HasColumnName("TotalAmount")
                .HasPrecision(18, 2)
                .IsRequired();
        });

        builder.Navigation(order => order.TotalAmount).IsRequired();

        builder.HasIndex(order => order.OrderNumber).IsUnique();
        builder.HasIndex(order => order.CustomerId);
        builder.HasIndex(order => order.Status);
    }
}
