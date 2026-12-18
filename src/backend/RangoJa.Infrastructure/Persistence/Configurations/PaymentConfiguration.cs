using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasOne(x => x.Order).WithOne(x => x.Payment).HasForeignKey<Payment>(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PaymentProvider).WithMany(x => x.Payments)
            .HasForeignKey(x => x.PaymentProviderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.AntiFraudAnalysis).WithOne(x => x.Payment)
            .HasForeignKey<Payment>(x => x.AntiFraudAnalysisId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PaymentReceipt).WithOne(x => x.Payment)
            .HasForeignKey<Payment>(x => x.PaymentReceiptId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.ToTable(t => t.HasCheckConstraint("CK_Payments_Value", "CAST(Value AS REAL) >= 0"));
    }
}
