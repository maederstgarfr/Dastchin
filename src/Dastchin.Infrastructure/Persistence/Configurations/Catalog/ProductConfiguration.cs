
using Dastchin.Domain.Entities.Catalog;
using Dastchin.Domain.Entities.Stores;
using Dastchin.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dastchin.Infrastructure.Persistence.Configurations.Catalog;

/// <summary>
/// Configures the Product aggregate mapping.
/// </summary>
public sealed class ProductConfiguration
    : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        // Table name and primary key.
        builder.ToTable("Products");

        builder.HasKey(product => product.Id);

        // Domain events are not persisted.
        builder.Ignore(entity => entity.DomainEvents);
        
        // Basic product properties.
        builder.Property(product => product.StoreId)
            .IsRequired();

        builder.Property(product => product.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(product => product.Description)
            .HasMaxLength(5000);

        builder.Property(product => product.CategoryId)
            .IsRequired();

        builder.Property(product => product.Type)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(product => product.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(product => product.HasVariants)
            .IsRequired();

        builder.Property(product => product.StockQuantity);

        builder.Property(product => product.RejectionReason)
            .HasMaxLength(1000);
            
        builder.Property(product => product.CreatedAt)
            .IsRequired();

        builder.Property(product => product.UpdatedAt);

        // Ignore the computed availability property.
        builder.Ignore(product => product.IsAvailable);

        // Product belongs to a store.
        builder.HasOne<Store>()
            .WithMany()
            .HasForeignKey(product => product.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        // Product belongs to a category.
        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Map the optional product price value object.
        builder.OwnsOne(product => product.Price, money =>
        {
            money.Property(value => value.Amount)
                .HasColumnName("PriceAmount")
                .HasPrecision(18, 2);
        });

        builder.Navigation(product => product.Price)
            .IsRequired(false);

        // Map the optional handmade product details value object.
        builder.OwnsOne(product => product.HandmadeDetails, details =>
        {
            details.Property(value => value.MakerName)
                .HasColumnName("Handmade_MakerName")
                .HasMaxLength(500);

            details.Property(value => value.Materials)
                .HasColumnName("Handmade_Materials")
                .HasMaxLength(500);

            details.Property(value => value.ProductionMethod)
                .HasColumnName("Handmade_ProductionMethod")
                .HasMaxLength(500);

            details.Property(value => value.PreparationTimeDays)
                .HasColumnName("Handmade_PreparationTimeDays");

            details.Property(value => value.IsCustomizable)
                .HasColumnName("Handmade_IsCustomizable");

            details.Property(value => value.CustomizationOptions)
                .HasColumnName("Handmade_CustomizationOptions")
                .HasMaxLength(500);

            details.Property(value => value.IsMadeToOrder)
                .HasColumnName("Handmade_IsMadeToOrder");
        });

        builder.Navigation(product => product.HandmadeDetails)
            .IsRequired(false);

        // Map product variants as child entities.
        builder.HasMany(product => product.Variants)
            .WithOne()
            .HasForeignKey(variant => variant.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(product => product.Variants)
            .HasField("_variants")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Map product images as child entities.
        builder.HasMany(product => product.Images)
            .WithOne()
            .HasForeignKey(image => image.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(product => product.Images)
            .HasField("_images")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Indexes for product filtering and seller catalog queries.
        builder.HasIndex(product => product.StoreId);

        builder.HasIndex(product => product.CategoryId);

        builder.HasIndex(product => product.Status);

        builder.HasIndex(product => new
        {
            product.StoreId,
            product.Status
        });
    }
}
