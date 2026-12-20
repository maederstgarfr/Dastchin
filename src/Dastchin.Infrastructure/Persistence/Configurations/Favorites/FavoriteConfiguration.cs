
using Dastchin.Domain.Entities.Favorites;
using Dastchin.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dastchin.Infrastructure.Persistence.Configurations.Favorites;

/// <summary>
/// Configures the Favorite entity mapping.
/// </summary>
public sealed class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
    public void Configure(EntityTypeBuilder<Favorite> builder)
    {
        builder.ToTable("Favorites");
        builder.HasKey(favorite => favorite.Id);

        // Domain events are not persisted.
        builder.Ignore(entity => entity.DomainEvents);
        
        builder.Property(favorite => favorite.CustomerId).IsRequired();
        builder.Property(favorite => favorite.ProductId).IsRequired();
        builder.Property(favorite => favorite.CreatedAt).IsRequired();

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(favorite => favorite.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // Prevent duplicate favorites for the same customer and product.
        builder.HasIndex(favorite => new
        {
            favorite.CustomerId,
            favorite.ProductId
        }).IsUnique();
    }
}
