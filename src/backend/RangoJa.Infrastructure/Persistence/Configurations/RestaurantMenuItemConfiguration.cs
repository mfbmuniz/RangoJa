using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class RestaurantMenuItemConfiguration : IEntityTypeConfiguration<RestaurantMenuItem>
{
    public void Configure(EntityTypeBuilder<RestaurantMenuItem> builder)
    {
        builder.ToTable("RestaurantMenuItems");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasOne(x => x.RestaurantMenu).WithMany(x => x.Items).HasForeignKey(x => x.RestaurantMenuId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Category).WithMany(x => x.MenuItems).HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Inventory).WithMany(x => x.MenuItems).HasForeignKey(x => x.InventoryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.Description).IsRequired();
        builder.ToTable(t => t.HasCheckConstraint("CK_RestaurantMenuItems_1", "CAST(Price AS REAL) >= 0"));
        builder.ToTable(t => t.HasCheckConstraint("CK_RestaurantMenuItems_2", "PreparationTimeMinutes >= 0"));
    }
}
