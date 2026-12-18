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
        services.AddScoped<IHealthService, HealthService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IAddressService, AddressService>();
        services.AddScoped<IPhoneService, PhoneService>();
        services.AddScoped<IRestaurantService, RestaurantService>();
        services.AddScoped<ILocationService, LocationService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRestaurantMenuService, RestaurantMenuService>();
        services.AddScoped<IRestaurantInventoryService, RestaurantInventoryService>();
        services.AddScoped<ISalesChannelService, SalesChannelService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IGlobalConfigurationService, GlobalConfigurationService>();
        services.AddScoped<IReferenceDataService, ReferenceDataService>();
        return services;
    }
}
