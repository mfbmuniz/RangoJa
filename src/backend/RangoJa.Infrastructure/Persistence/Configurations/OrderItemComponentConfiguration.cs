using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class OrderItemComponentConfiguration : IEntityTypeConfiguration<OrderItemComponent>
{
    public void Configure(EntityTypeBuilder<OrderItemComponent> builder)
    {
        builder.ToTable("OrderItemComponents");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasOne(x => x.OrderItem).WithMany(x => x.Components).HasForeignKey(x => x.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.RestaurantMenuItem).WithMany(x => x.OrderItemComponents)
            .HasForeignKey(x => x.RestaurantMenuItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.ToTable(t => t.HasCheckConstraint("CK_OrderItemComponents_1", "CAST(Quantity AS REAL) > 0"));
        builder.ToTable(t => t.HasCheckConstraint("CK_OrderItemComponents_2", "CAST(UnitPrice AS REAL) >= 0 AND CAST(Subtotal AS REAL) >= 0"));
    }
}
