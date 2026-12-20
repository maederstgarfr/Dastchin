
using Dastchin.Domain.Entities.Carts;
using Dastchin.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dastchin.Infrastructure.Persistence.Configurations.Carts;

/// <summary>
/// Configures the Cart aggregate and its owned items.
/// </summary>
public sealed class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("Carts");
        builder.HasKey(cart => cart.Id);

        builder.Property(cart => cart.CustomerId).IsRequired();
        builder.Property(cart => cart.CreatedAt).IsRequired();
        builder.Property(cart => cart.UpdatedAt);

        builder.Ignore(cart => cart.DomainEvents);

        builder.OwnsMany(cart => cart.Items, item =>
        {
            item.ToTable("CartItems");

            item.WithOwner().HasForeignKey("CartId");

            item.Property<Guid>("Id").ValueGeneratedNever();
            item.HasKey("CartId", "Id");

            item.Property(value => value.ProductId).IsRequired();
            item.Property(value => value.ProductVariantId);
            item.Property(value => value.Quantity).IsRequired();

            // Configure product relationships.
            item.HasOne<Product>()
                .WithMany()
                .HasForeignKey(value => value.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            item.HasOne<ProductVariant>()
                .WithMany()
                .HasForeignKey(value => value.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);

            item.HasIndex(value => value.ProductId);
        });

        builder.Navigation(cart => cart.Items)
            .HasField("_items")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Ensure each customer has only one cart.
        builder.HasIndex(cart => cart.CustomerId).IsUnique();
    }
}
