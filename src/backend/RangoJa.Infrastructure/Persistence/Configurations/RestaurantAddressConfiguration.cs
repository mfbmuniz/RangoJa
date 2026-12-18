using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class RestaurantAddressConfiguration : IEntityTypeConfiguration<RestaurantAddress>
{
    public void Configure(EntityTypeBuilder<RestaurantAddress> builder)
    {
        builder.ToTable("RestaurantAddresses");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasOne(x => x.Restaurant).WithMany(x => x.RestaurantAddresses)
            .HasForeignKey(x => x.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Address).WithMany(x => x.RestaurantAddresses).HasForeignKey(x => x.AddressId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.RestaurantId, x.AddressId }).IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
