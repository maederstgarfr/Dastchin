
using Dastchin.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dastchin.Infrastructure.Persistence.Configurations.Catalog;

/// <summary>
/// Configures the ProductImage entity mapping.
/// </summary>
public sealed class ProductImageConfiguration
    : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        // Table name and primary key.
        builder.ToTable("ProductImages");

        builder.HasKey(image => image.Id);

        // Product relationship key.
        builder.Property(image => image.ProductId)
            .IsRequired();

        // Image properties.
        builder.Property(image => image.ImageUrl)
            .IsRequired()
            .HasMaxLength(2048);

        builder.Property(image => image.AltText)
            .HasMaxLength(300);

        builder.Property(image => image.SortOrder)
            .IsRequired();

        builder.Property(image => image.IsPrimary)
            .IsRequired();

        // Index for ordering product images.
        builder.HasIndex(image => new
        {
            image.ProductId,
            image.SortOrder
        });

        // Each product can have only one primary image.
        builder.HasIndex(image => image.ProductId)
            .IsUnique()
            .HasFilter("\"IsPrimary\" = TRUE");
    }
}
