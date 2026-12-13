using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace RangoJa.Infrastructure.Persistence.Database;

public sealed class DatabaseInitializer
{
    private readonly RangoJaDbContext _context;

    public DatabaseInitializer(RangoJaDbContext context)
    {
        _context = context;
    }

    public void Initialize()
    {
        Console.WriteLine("[Database] Iniciando banco de dados...");

        ApplyMigrations();

        ExecuteSeeds();

        Console.WriteLine("[Database] Inicialização concluída.");
    }

    private void ApplyMigrations()
    {
        Console.WriteLine("[Database] Aplicando migrations...");

        _context.Database.Migrate();

        Console.WriteLine("[Database] Migrations concluídas.");
    }

    private void ExecuteSeeds()
    {
        Console.WriteLine("[Database] Executando seeds...");

        var assembly = typeof(DatabaseInitializer).Assembly;

        var resources = assembly
            .GetManifestResourceNames()
            .Where(x => x.Contains(
                ".Persistence.Seeds.",
                StringComparison.Ordinal))
            .Where(x => x.EndsWith(
                ".sql",
                StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToList();

        using var transaction = _context.Database.BeginTransaction();

        try
        {
            foreach (var resource in resources)
            {
                using var stream =assembly.GetManifestResourceStream(resource)?? throw new InvalidOperationException($"Script não encontrado: {resource}");

                using var reader = new StreamReader(stream);

                var sql = reader.ReadToEnd();

                Console.WriteLine($"[Database] Executando: {resource}");

                _context.Database.ExecuteSqlRaw(sql);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }

        Console.WriteLine("[Database] Seeds concluídos.");
    }
}
