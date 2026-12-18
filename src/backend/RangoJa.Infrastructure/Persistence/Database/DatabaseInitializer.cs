using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using RangoJa.Domain.Entities;
using RangoJa.Domain.Enums;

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
        var resources = assembly.GetManifestResourceNames()
            .Where(x => x.Contains(".Persistence.Seeds.", StringComparison.Ordinal))
            .Where(x => x.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToList();
        using var transaction = _context.Database.BeginTransaction();
        try
        {
            foreach (var resource in resources)
            {
                if (resource.EndsWith(".S002_Demonstration.sql", StringComparison.Ordinal))
                {
                    SeedDemonstrationUsers();
                }

                using var stream = assembly.GetManifestResourceStream(resource) ?? throw new InvalidOperationException($"Script não encontrado: {resource}");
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

    private void SeedDemonstrationUsers()
    {
        var hasher = new PasswordHasher<User>();
        var users = new (string Name, string Email)[]

{
            ("Administrator", "admin@rangoja.example"),
            ("Developer", "dev@rangoja.example"),
            ("Client", "client@rangoja.example"),
            ("Restaurant Owner", "owner@rangoja.example"),
            ("Restaurant Employee", "employee@rangoja.example"),
            ("Delivery Boy", "delivery@rangoja.example"),
            ("Technical Support", "support@rangoja.example")
};
        foreach (var (name, email) in users)
        {
            if (_context.Users.IgnoreQueryFilters().Any(x => x.Email == email))
            {
                continue;
            }

            var user = new User

            {
                Name = name,
                Email = email,
                UserStatus = UserStatus.Active
            };
            user.PasswordHash = hasher.HashPassword(user, "123456");
            _context.Users.Add(user);
        }

        _context.SaveChanges();
    }
}
