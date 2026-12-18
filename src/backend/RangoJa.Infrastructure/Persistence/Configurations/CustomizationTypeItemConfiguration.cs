using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class CustomizationTypeItemConfiguration : IEntityTypeConfiguration<CustomizationTypeItem>
{
    public void Configure(EntityTypeBuilder<CustomizationTypeItem> builder)
    {
        builder.ToTable("CustomizationTypeItems");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasOne(x => x.RestaurantMenuItem).WithMany(x => x.CustomizationTypeItems)
            .HasForeignKey(x => x.RestaurantMenuItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.CustomizationType).WithMany(x => x.Items)
            .HasForeignKey(x => x.CustomizationTypeId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.RestaurantMenuItemId, x.CustomizationTypeId }).IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
