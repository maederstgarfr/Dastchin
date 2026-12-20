
using Dastchin.Domain.Entities.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dastchin.Infrastructure.Persistence.Configurations.Stores;

/// <summary>
/// Configures the Store entity mapping.
/// </summary>
public sealed class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> builder)
    {
        // Configure the table and primary key.
        builder.ToTable("Stores");
        builder.HasKey(store => store.Id);
        
        // Domain events are not persisted.
        builder.Ignore(entity => entity.DomainEvents);

        // Configure store information.
        builder.Property(store => store.OwnerId)
            .IsRequired();

        builder.Property(store => store.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(store => store.Description)
            .HasMaxLength(1000);

        builder.Property(store => store.LogoUrl)
            .HasMaxLength(2048);

        // Store enum values as integers.
        builder.Property(store => store.Status)
            .HasConversion<int>()
            .IsRequired();

        // Configure timestamps.
        builder.Property(store => store.CreatedAt)
            .IsRequired();

        builder.Property(store => store.UpdatedAt);

        // Configure indexes for common queries.
        builder.HasIndex(store => store.OwnerId);
        builder.HasIndex(store => store.Status);
    }
}
