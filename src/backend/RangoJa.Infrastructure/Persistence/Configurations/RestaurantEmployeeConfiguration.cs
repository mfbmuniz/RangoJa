using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class RestaurantEmployeeConfiguration : IEntityTypeConfiguration<RestaurantEmployee>
{
    public void Configure(EntityTypeBuilder<RestaurantEmployee> builder)
    {
        builder.ToTable("RestaurantEmployees");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasOne(x => x.Restaurant).WithMany(x => x.Employees).HasForeignKey(x => x.RestaurantId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.User).WithMany(x => x.RestaurantEmployees).HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.RestaurantId, x.UserId }).IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
    }
}
