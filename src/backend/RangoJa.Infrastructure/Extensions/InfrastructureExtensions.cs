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

namespace RangoJa.Infrastructure.Extensions;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
    {
        var connectionString =configuration.GetConnectionString("DefaultConnection")?? throw new InvalidOperationException("Connection string não configurada.");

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
        services.AddScoped<IHealthRepository,HealthRepository>();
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
        services.AddScoped<IDatabaseExplorerService,DatabaseExplorerService>();

        return services;
    }
}
