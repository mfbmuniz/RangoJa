using RangoJa.API.Extensions;
using RangoJa.Core.Extensions;
using RangoJa.Infrastructure.Extensions;
using RangoJa.Infrastructure.Persistence.Database;

namespace RangoJa.App;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        // Chave exclusiva para a demonstração local; outros ambientes devem configurá-la externamente.
        if (builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(builder.Configuration["Jwt:Key"]))
        {
            builder.Configuration["Jwt:Key"] = "RangoJa-demo-local-key-change-before-production-2026";
        }

        builder.Services.AddApi();
        builder.Services.AddCore();
        builder.Services.AddInfrastructure(builder.Configuration);
        var app = builder.Build();
        try
        {
            using var scope = app.Services.CreateScope();
            var databaseInitializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
            databaseInitializer.Initialize();
        }
        catch
        {
            app.DisposeAsync().AsTask().GetAwaiter().GetResult();
            throw;
        }

        app.UseApi();
        app.Run();
    }
}
