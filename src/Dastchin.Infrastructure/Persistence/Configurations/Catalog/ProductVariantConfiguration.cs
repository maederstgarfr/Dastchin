
using Dastchin.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dastchin.Infrastructure.Persistence.Configurations.Catalog;

/// <summary>
/// Configures the ProductVariant entity mapping.
/// </summary>
public sealed class ProductVariantConfiguration
    : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        // Table name and primary key.
        builder.ToTable("ProductVariants");

        builder.HasKey(variant => variant.Id);

        // Product relationship key.
        builder.Property(variant => variant.ProductId)
            .IsRequired();

        // Variant properties.
        builder.Property(variant => variant.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(variant => variant.SKU)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(variant => variant.StockQuantity)
            .IsRequired();

        builder.Property(variant => variant.IsActive)
            .IsRequired();

        // Ignore computed availability property.
        builder.Ignore(variant => variant.IsAvailable);

        // Map the required Money value object.
        builder.OwnsOne(variant => variant.Price, money =>
        {
            money.Property(value => value.Amount)
                .HasColumnName("PriceAmount")
                .HasPrecision(18, 2)
                .IsRequired();
        });

        builder.Navigation(variant => variant.Price)
            .IsRequired();

        // A SKU must be unique within its product.
        builder.HasIndex(variant => new
        {
            variant.ProductId,
            variant.SKU
        })
        .IsUnique();
    }
}
