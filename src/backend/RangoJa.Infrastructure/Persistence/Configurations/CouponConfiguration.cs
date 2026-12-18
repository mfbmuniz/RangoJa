using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("Coupons");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Coupons_Amounts",
            "CAST(DiscountValue AS REAL) >= 0 AND (MinimumOrderValue IS NULL OR CAST(MinimumOrderValue AS REAL) >= 0) AND (MaximumDiscountValue IS NULL OR CAST(MaximumDiscountValue AS REAL) >= 0)"));
    }
}
