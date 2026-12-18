using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
{
    public void Configure(EntityTypeBuilder<Delivery> builder)
    {
        builder.ToTable("Deliveries");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasOne(x => x.Order).WithOne(x => x.Delivery).HasForeignKey<Delivery>(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.DeliveryBoy).WithMany(x => x.Deliveries).HasForeignKey(x => x.DeliveryBoyId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.FreightCharge).WithMany(x => x.Deliveries)
            .HasForeignKey(x => x.FreightChargeId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.OriginAddress).WithMany(x => x.OriginDeliveries)
            .HasForeignKey(x => x.OriginAddressId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.DestinationAddress).WithMany(x => x.DestinationDeliveries)
            .HasForeignKey(x => x.DestinationAddressId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.IsAuthorized).HasDefaultValue(false);
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Deliveries_Values",
            "CAST(FreightValue AS REAL) >= 0 AND (DistanceKm IS NULL OR CAST(DistanceKm AS REAL) >= 0) AND (EstimatedDeliveryMinutes IS NULL OR EstimatedDeliveryMinutes >= 0)"));
    }
}
