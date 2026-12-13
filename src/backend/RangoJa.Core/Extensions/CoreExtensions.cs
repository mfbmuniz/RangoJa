using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using RangoJa.Core.Interfaces.Services;
using RangoJa.Core.Services;

namespace RangoJa.Core.Extensions;

public static class CoreExtensions
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddScoped<IHealthService,HealthService>();

        return services;
    }
}
