using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace RangoJa.API.Extensions;

public static class ApiExtensions
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddControllers().AddApplicationPart(typeof(ApiExtensions).Assembly);
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition(
                "Bearer",
                new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Informe o token retornado pelo login."
                });
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>() });
        });
        return services;
    }

    public static WebApplication UseApi(this WebApplication app)
    {
        app.Use(async (context, next) =>
        {
            try
            {
                await next(context);
            }
            catch (NotImplementedException)
            {
                context.Response.StatusCode = 501;
                await Microsoft.AspNetCore.Http.HttpResponseJsonExtensions.WriteAsJsonAsync(context.Response, new
                {
                    message = "Funcionalidade pendente de implementação de negócio."
                });
            }
            catch (ArgumentException ex)
            {
                context.Response.StatusCode = 400;
                await Microsoft.AspNetCore.Http.HttpResponseJsonExtensions.WriteAsJsonAsync(context.Response, new
                {
                    message = ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                context.Response.StatusCode = 404;
                await Microsoft.AspNetCore.Http.HttpResponseJsonExtensions.WriteAsJsonAsync(
                    context.Response, new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                context.Response.StatusCode = 403;
                await Microsoft.AspNetCore.Http.HttpResponseJsonExtensions.WriteAsJsonAsync(context.Response, new
                {
                    message = "Acesso não autorizado ao recurso."
                });
            }
            catch (InvalidOperationException ex)
            {
                context.Response.StatusCode = 409;
                await Microsoft.AspNetCore.Http.HttpResponseJsonExtensions.WriteAsJsonAsync(
                    context.Response, new { message = ex.Message });
            }
        });
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        return app;
    }
}
