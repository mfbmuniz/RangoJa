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
            app.DisposeAsync()
                .AsTask()
                .GetAwaiter()
                .GetResult();

            throw;
        }

        app.UseApi();

        app.Run();
    }
}