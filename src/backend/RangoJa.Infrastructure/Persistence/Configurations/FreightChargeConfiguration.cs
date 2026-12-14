using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class FreightChargeConfiguration : IEntityTypeConfiguration<FreightCharge>
{
    public void Configure(EntityTypeBuilder<FreightCharge> builder)
    {
        builder.ToTable("FreightCharges");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.ToTable(t => t.HasCheckConstraint("CK_FreightCharges_1", "CAST(BaseValue AS REAL) >= 0 AND CAST(DeliveryRadius AS REAL) >= 0"));
    }
}
