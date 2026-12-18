using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class CustomizationTypeConfiguration : IEntityTypeConfiguration<CustomizationType>
{
    public void Configure(EntityTypeBuilder<CustomizationType> builder)
    {
        builder.ToTable("CustomizationTypes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Code).IsRequired().HasMaxLength(200);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}
