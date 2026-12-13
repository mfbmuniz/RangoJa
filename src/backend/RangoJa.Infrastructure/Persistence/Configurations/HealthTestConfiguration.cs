using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class HealthTestConfiguration: IEntityTypeConfiguration<HealthTest>
{
    public void Configure(EntityTypeBuilder<HealthTest> builder)
    {
        builder.ToTable("HealthTest");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Mensagem)
            .IsRequired()
            .HasMaxLength(200);
    }
}
