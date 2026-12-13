using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace RangoJa.API.Extensions;

public static class ApiExtensions
{
    public static IServiceCollection AddApi(
        this IServiceCollection services)
    {
        services
            .AddControllers()
            .AddApplicationPart(
                typeof(ApiExtensions).Assembly);

        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen();

        return services;
    }

    public static WebApplication UseApi(
        this WebApplication app)
    {
        app.UseSwagger();

        app.UseSwaggerUI();

        app.MapControllers();

        return app;
    }
}