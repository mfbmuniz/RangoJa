using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class RestaurantMenuConfiguration : IEntityTypeConfiguration<RestaurantMenu>
{
    public void Configure(EntityTypeBuilder<RestaurantMenu> builder)
    {
        builder.ToTable("RestaurantMenus");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasOne(x => x.Restaurant).WithMany(x => x.Menus).HasForeignKey(x => x.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.RestaurantId).IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL AND \"MenuStatus\" = 1");
    }
}
