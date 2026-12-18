using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class RestaurantCategoryConfiguration : IEntityTypeConfiguration<RestaurantCategory>
{
    public void Configure(EntityTypeBuilder<RestaurantCategory> builder)
    {
        builder.ToTable("RestaurantCategories");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasOne(x => x.Restaurant).WithMany(x => x.RestaurantCategories)
            .HasForeignKey(x => x.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Category).WithMany(x => x.RestaurantCategories)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.RestaurantId, x.CategoryId }).IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
