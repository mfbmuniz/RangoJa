using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RangoJa.Infrastructure.Persistence.Database;


/*Observação: essa fábrica pertence à infraestrutura do Entity Framework e não será contabilizada como o Factory Method exigido no RF04.*/
public sealed class RangoJaDbContextFactory : IDesignTimeDbContextFactory<RangoJaDbContext>
{
    public RangoJaDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<RangoJaDbContext>();

        optionsBuilder.UseSqlite("Data Source=RangoJaDesignTime;Mode=Memory;Cache=Shared;Foreign Keys=True;Pooling=False");

        return new RangoJaDbContext(optionsBuilder.Options);
    }
}