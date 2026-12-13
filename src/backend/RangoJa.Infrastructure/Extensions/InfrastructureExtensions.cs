using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Infrastructure.Persistence.Database;
using RangoJa.Infrastructure.Persistence.Repositories;

namespace RangoJa.Infrastructure.Extensions;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
    {
        var connectionString =configuration.GetConnectionString("DefaultConnection")?? throw new InvalidOperationException("Connection string não configurada.");

        // Mantém o SQLite em memória durante a execução.
        // esse uso de AddSingleton() não substitui o Singleton clássico que farei para as configurações globais do RF03.
        services.AddSingleton<SqliteDatabase>(_ => new SqliteDatabase(connectionString));

        // Configuração do Entity Framework.
        services.AddDbContext<RangoJaDbContext>((serviceProvider, options) =>
            {
                var database = serviceProvider.GetRequiredService<SqliteDatabase>();

                options.UseSqlite(database.ConnectionString);
            });

        // Inicializador do banco.
        services.AddScoped<DatabaseInitializer>();

        // Repositories.
        services.AddScoped<IHealthRepository,HealthRepository>();

        return services;
    }
}