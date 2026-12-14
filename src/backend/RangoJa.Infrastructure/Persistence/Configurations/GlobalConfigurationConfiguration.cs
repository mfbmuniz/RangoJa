using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class GlobalConfigurationConfiguration : IEntityTypeConfiguration<GlobalConfiguration>
{
    public void Configure(EntityTypeBuilder<GlobalConfiguration> builder)
    {
        builder.ToTable("GlobalConfigurations");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.ToTable(t => t.HasCheckConstraint("CK_GlobalConfigurations_1", "CAST(ServiceTax AS REAL) >= 0"));
        builder.ToTable(t => t.HasCheckConstraint("CK_GlobalConfigurations_2", "CAST(MaxDeliveryRadius AS REAL) > 0"));
    }
}
