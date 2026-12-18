using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class RestaurantInventoryConfiguration : IEntityTypeConfiguration<RestaurantInventory>
{
    public void Configure(EntityTypeBuilder<RestaurantInventory> builder)
    {
        builder.ToTable("RestaurantInventory");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasOne(x => x.Restaurant).WithMany(x => x.Inventory).HasForeignKey(x => x.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.ReservedQuantity).HasDefaultValue(0m);
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_RestaurantInventory_1",
            "CAST(CurrentQuantity AS REAL) >= 0 AND CAST(MinimumQuantity AS REAL) >= 0 AND CAST(ReservedQuantity AS REAL) >= 0 AND CAST(ReservedQuantity AS REAL) <= CAST(CurrentQuantity AS REAL)"));
    }
}
