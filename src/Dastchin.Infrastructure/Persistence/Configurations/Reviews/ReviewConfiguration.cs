
using Dastchin.Domain.Entities.Reviews;
using Dastchin.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dastchin.Infrastructure.Persistence.Configurations.Reviews;

/// <summary>
/// Configures the Review entity mapping.
/// </summary>
public sealed class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews", table =>
        {
            table.HasCheckConstraint(
                "CK_Reviews_Rating_Range",
                "\"Rating\" >= 1 AND \"Rating\" <= 5");
        });

        builder.HasKey(review => review.Id);

        builder.Property(review => review.ProductId).IsRequired();
        builder.Property(review => review.CustomerId).IsRequired();
        builder.Property(review => review.Rating).IsRequired();

        builder.Property(review => review.Comment)
            .HasMaxLength(2000);

        builder.Property(review => review.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(review => review.RejectionReason)
            .HasMaxLength(1000);

        builder.Property(review => review.CreatedAt).IsRequired();
        builder.Property(review => review.UpdatedAt);
        builder.Property(review => review.ReviewedAt);

        builder.Ignore(review => review.DomainEvents);

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(review => review.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(review => review.ProductId);
        builder.HasIndex(review => review.CustomerId);
    }
}
