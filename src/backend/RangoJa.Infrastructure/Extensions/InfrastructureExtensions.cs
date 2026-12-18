using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Infrastructure.Persistence.Database;
using RangoJa.Infrastructure.Persistence.Repositories;
using RangoJa.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using RangoJa.Domain.Entities;
using RangoJa.Domain.Enums;
using RangoJa.Infrastructure.Identity;

namespace RangoJa.Infrastructure.Extensions;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string não configurada.");
        // Mantém o SQLite em memória durante a execução.
        // esse uso de AddSingleton() não substitui o Singleton clássico que farei para as configurações globais do RF03.
        // Registra SqliteDatabase com ciclo de vida Singleton,
        // mantendo uma única instância por container de dependências
        // durante toda a execução da aplicação.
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
        services.AddScoped<IHealthRepository, HealthRepository>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IGlobalConfigurationRepository, GlobalConfigurationRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRoleRepository, PermissionRoleRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IUserConfigurationRepository, UserConfigurationRepository>();
        services.AddScoped<IUserTokenRepository, UserTokenRepository>();
        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<IStateRepository, StateRepository>();
        services.AddScoped<ICityRepository, CityRepository>();
        services.AddScoped<IAddressRepository, AddressRepository>();
        services.AddScoped<IPhoneRepository, PhoneRepository>();
        services.AddScoped<IUserAddressRepository, UserAddressRepository>();
        services.AddScoped<IUserPhoneRepository, UserPhoneRepository>();
        services.AddScoped<IRestaurantRepository, RestaurantRepository>();
        services.AddScoped<IRestaurantAccessRepository, RestaurantAccessRepository>();
        services.AddScoped<IRestaurantOwnerRepository, RestaurantOwnerRepository>();
        services.AddScoped<IRestaurantEmployeeRepository, RestaurantEmployeeRepository>();
        services.AddScoped<IRestaurantAddressRepository, RestaurantAddressRepository>();
        services.AddScoped<IRestaurantPhoneRepository, RestaurantPhoneRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IRestaurantCategoryRepository, RestaurantCategoryRepository>();
        services.AddScoped<IRestaurantMenuRepository, RestaurantMenuRepository>();
        services.AddScoped<IRestaurantInventoryRepository, RestaurantInventoryRepository>();
        services.AddScoped<IRestaurantMenuItemRepository, RestaurantMenuItemRepository>();
        services.AddScoped<IRecipeItemRepository, RecipeItemRepository>();
        services.AddScoped<ISalesChannelRepository, SalesChannelRepository>();
        services.AddScoped<IOrderStatusRepository, OrderStatusRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderItemRepository, OrderItemRepository>();
        services.AddScoped<IOrderItemComponentRepository, OrderItemComponentRepository>();
        services.AddScoped<IFreightChargeRepository, FreightChargeRepository>();
        services.AddScoped<IDeliveryRepository, DeliveryRepository>();
        services.AddScoped<IPaymentProviderRepository, PaymentProviderRepository>();
        services.AddScoped<IAntiFraudAnalysisRepository, AntiFraudAnalysisRepository>();
        services.AddScoped<IPaymentReceiptRepository, PaymentReceiptRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<ICouponRepository, CouponRepository>();
        services.AddScoped<IDatabaseExplorerService, DatabaseExplorerService>();
        services.AddIdentityCore<User>(options => options.User.RequireUniqueEmail = true)
            .AddUserStore<UserStore>();
        services.AddScoped<IAccountStore, AccountStore>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IContactLinks, ContactLinks>();
        services.AddScoped<IAccessTokenGenerator, JwtAccessTokenGenerator>();
        services.AddScoped<IRecoveryEmailSender, SmtpRecoveryEmailSender>();
        services.AddScoped<ICustomizationTypeItemsRepository, CustomizationTypeItemsRepository>();
        services.AddScoped<ICustomizationTypesRepository, CustomizationTypesRepository>();
        var jwtKey = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Chave JWT não configurada.");
        if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
        {
            throw new InvalidOperationException("A chave JWT deve ter pelo menos 32 bytes.");
        }

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters

            {
                ValidateIssuer = true,
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = configuration["Jwt:Audience"],
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    var db = context.HttpContext.RequestServices.GetRequiredService<RangoJaDbContext>();
                    if (!long.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
                        || !await db.Users.AnyAsync(x => x.Id == id && x.UserStatus == UserStatus.Active))
                    {
                        context.Fail("Usuário indisponível.");
                        return;
                    }

                    var identity = (ClaimsIdentity)context.Principal!.Identity!;
                    foreach (var claim in identity.FindAll(ClaimTypes.Role).ToList())
                    {
                        identity.RemoveClaim(claim);
                    }

                    var roles = await db.UserRoles.Where(x => x.UserId == id).Select(x => x.Role.Name).ToListAsync();
                    foreach (var role in roles)
                    {
                        identity.AddClaim(new Claim(ClaimTypes.Role, role));
                    }
                }
            };
        });
        services.AddAuthorization();
        return services;
    }
}
