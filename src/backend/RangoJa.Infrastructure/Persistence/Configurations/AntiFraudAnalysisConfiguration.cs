using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class AntiFraudAnalysisConfiguration : IEntityTypeConfiguration<AntiFraudAnalysis>
{
    public void Configure(EntityTypeBuilder<AntiFraudAnalysis> builder)
    {
        builder.ToTable("AntiFraudAnalyses");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}
