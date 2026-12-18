using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasOne(x => x.User).WithMany(x => x.Orders).HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Restaurant).WithMany(x => x.Orders).HasForeignKey(x => x.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.SalesChannel).WithMany(x => x.Orders).HasForeignKey(x => x.SalesChannelId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.OrderStatus).WithMany(x => x.Orders).HasForeignKey(x => x.OrderStatusId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.OrderUniqueIdentifier).IsUnique();
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Orders_Amounts",
            "CAST(Subtotal AS REAL) >= 0 AND CAST(ServiceTax AS REAL) >= 0 AND CAST(ServiceAttendanceFee AS REAL) >= 0 AND CAST(DiscountValue AS REAL) >= 0 AND CAST(TotalPrice AS REAL) >= 0"));
    }
}
