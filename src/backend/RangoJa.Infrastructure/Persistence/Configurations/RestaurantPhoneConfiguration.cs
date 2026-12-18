using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class RestaurantPhoneConfiguration : IEntityTypeConfiguration<RestaurantPhone>
{
    public void Configure(EntityTypeBuilder<RestaurantPhone> builder)
    {
        builder.ToTable("RestaurantPhones");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasOne(x => x.Restaurant).WithMany(x => x.RestaurantPhones)
            .HasForeignKey(x => x.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Phone).WithMany(x => x.RestaurantPhones).HasForeignKey(x => x.PhoneId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.RestaurantId, x.PhoneId }).IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
