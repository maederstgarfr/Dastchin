
using Dastchin.Domain.Entities.Orders;
using Dastchin.Domain.Entities.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dastchin.Infrastructure.Persistence.Configurations.Orders;

/// <summary>
/// Configures the SellerOrder aggregate and its owned objects.
/// </summary>
public sealed class SellerOrderConfiguration
    : IEntityTypeConfiguration<SellerOrder>
{
    public void Configure(EntityTypeBuilder<SellerOrder> builder)
    {
        builder.ToTable("SellerOrders");
        builder.HasKey(order => order.Id);

        builder.Property(order => order.OrderId).IsRequired();
        builder.Property(order => order.StoreId).IsRequired();

        builder.Property(order => order.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(order => order.CreatedAt).IsRequired();

        builder.Ignore(order => order.DomainEvents);

        // Configure relationships.
        builder.HasOne<Order>()
            .WithMany()
            .HasForeignKey(order => order.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Store>()
            .WithMany()
            .HasForeignKey(order => order.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure the shipping address.
        builder.OwnsOne(order => order.ShippingAddress, address =>
        {
            address.Property(value => value.Province)
                .HasColumnName("Shipping_Province")
                .HasMaxLength(100)
                .IsRequired();

            address.Property(value => value.City)
                .HasColumnName("Shipping_City")
                .HasMaxLength(100)
                .IsRequired();

            address.Property(value => value.Street)
                .HasColumnName("Shipping_Street")
                .HasMaxLength(500)
                .IsRequired();

            address.Property(value => value.PostalCode)
                .HasColumnName("Shipping_PostalCode")
                .HasMaxLength(10)
                .IsRequired();

            address.Property(value => value.BuildingNumber)
                .HasColumnName("Shipping_BuildingNumber")
                .HasMaxLength(50);

            address.Property(value => value.Unit)
                .HasColumnName("Shipping_Unit")
                .HasMaxLength(50);
        });

        builder.Navigation(order => order.ShippingAddress).IsRequired();

        // Configure subtotal.
        builder.OwnsOne(order => order.Subtotal, money =>
        {
            money.Property(value => value.Amount)
                .HasColumnName("SubtotalAmount")
                .HasPrecision(18, 2)
                .IsRequired();
        });

        builder.Navigation(order => order.Subtotal).IsRequired();

        // Configure total amount.
        builder.OwnsOne(order => order.TotalAmount, money =>
        {
            money.Property(value => value.Amount)
                .HasColumnName("TotalAmount")
                .HasPrecision(18, 2)
                .IsRequired();
        });

        builder.Navigation(order => order.TotalAmount).IsRequired();

        // Configure shipping information.
        builder.OwnsOne(order => order.Shipping, shipping =>
        {
            shipping.Property(value => value.Provider)
                .HasColumnName("Shipping_Provider")
                .HasMaxLength(150);

            shipping.Property(value => value.TrackingCode)
                .HasColumnName("Shipping_TrackingCode")
                .HasMaxLength(150);

            shipping.Property(value => value.ShippedAt)
                .HasColumnName("Shipping_ShippedAt");

            shipping.Property(value => value.DeliveredAt)
                .HasColumnName("Shipping_DeliveredAt");

            shipping.OwnsOne(value => value.ShippingCost, money =>
            {
                money.Property(value => value.Amount)
                    .HasColumnName("Shipping_CostAmount")
                    .HasPrecision(18, 2)
                    .IsRequired();
            });

            shipping.Navigation(value => value.ShippingCost).IsRequired();
        });

        builder.Navigation(order => order.Shipping).IsRequired();

        // Configure order items as owned entities.
        builder.OwnsMany(order => order.Items, item =>
        {
            item.ToTable("SellerOrderItems");

            item.WithOwner().HasForeignKey("SellerOrderId");

            item.Property<Guid>("Id").ValueGeneratedNever();
            item.HasKey("SellerOrderId", "Id");

            item.Property(value => value.ProductId).IsRequired();
            item.Property(value => value.ProductVariantId);

            item.Property(value => value.ProductName)
                .IsRequired()
                .HasMaxLength(200);

            item.Property(value => value.SKU)
                .HasMaxLength(64);

            item.Property(value => value.Quantity).IsRequired();

            item.OwnsOne(value => value.UnitPrice, money =>
            {
                money.Property(value => value.Amount)
                    .HasColumnName("UnitPriceAmount")
                    .HasPrecision(18, 2)
                    .IsRequired();
            });

            item.OwnsOne(value => value.LineTotal, money =>
            {
                money.Property(value => value.Amount)
                    .HasColumnName("LineTotalAmount")
                    .HasPrecision(18, 2)
                    .IsRequired();
            });

            item.Navigation(value => value.UnitPrice).IsRequired();
            item.Navigation(value => value.LineTotal).IsRequired();

            item.HasIndex(value => value.ProductId);
        });

        builder.Navigation(order => order.Items)
            .HasField("_items")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Prevent duplicate seller orders for the same store in one order.
        builder.HasIndex(order => new { order.OrderId, order.StoreId })
            .IsUnique();

        builder.HasIndex(order => order.StoreId);
        builder.HasIndex(order => order.Status);
    }
}
