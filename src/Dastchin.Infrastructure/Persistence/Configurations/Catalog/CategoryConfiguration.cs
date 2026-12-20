
using Dastchin.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dastchin.Infrastructure.Persistence.Configurations.Catalog;

/// <summary>
/// Configures the Category entity mapping.
/// </summary>
public sealed class CategoryConfiguration
    : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        // Table name and primary key.
        builder.ToTable("Categories");

        builder.HasKey(category => category.Id);

        // Domain events are not persisted.
        builder.Ignore(entity => entity.DomainEvents);
        
        // Required properties and column constraints.
        builder.Property(category => category.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(category => category.Slug)
            .IsRequired()
            .HasMaxLength(160);

        builder.Property(category => category.Description)
            .HasMaxLength(1000);

        builder.Property(category => category.SortOrder)
            .IsRequired();

        builder.Property(category => category.IsActive)
            .IsRequired();

        builder.Property(category => category.CreatedAt)
            .IsRequired();

        // Unique index for category slugs.
        builder.HasIndex(category => category.Slug)
            .IsUnique();

        // Self-referencing relationship.
        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(category => category.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
