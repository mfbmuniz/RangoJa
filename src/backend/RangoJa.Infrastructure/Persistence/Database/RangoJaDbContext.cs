using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RangoJa.Domain.Entities;
using RangoJa.Domain.Entities.Base;

namespace RangoJa.Infrastructure.Persistence.Database;

public class RangoJaDbContext : DbContext
{
    public RangoJaDbContext(DbContextOptions<RangoJaDbContext> options) : base(options)
    {
    }

    public DbSet<HealthTest> HealthTests => Set<HealthTest>();
    public DbSet<GlobalConfiguration> GlobalConfigurations => Set<GlobalConfiguration>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<PermissionRole> PermissionRoles => Set<PermissionRole>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<UserConfiguration> UserConfigurations => Set<UserConfiguration>();
    public DbSet<UserToken> UserTokens => Set<UserToken>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<State> States => Set<State>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Phone> Phones => Set<Phone>();
    public DbSet<UserAddress> UserAddresses => Set<UserAddress>();
    public DbSet<UserPhone> UserPhones => Set<UserPhone>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<RestaurantOwner> RestaurantOwners => Set<RestaurantOwner>();
    public DbSet<RestaurantEmployee> RestaurantEmployees => Set<RestaurantEmployee>();
    public DbSet<RestaurantAddress> RestaurantAddresses => Set<RestaurantAddress>();
    public DbSet<RestaurantPhone> RestaurantPhones => Set<RestaurantPhone>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<RestaurantCategory> RestaurantCategories => Set<RestaurantCategory>();
    public DbSet<RestaurantMenu> RestaurantMenus => Set<RestaurantMenu>();
    public DbSet<RestaurantInventory> RestaurantInventory => Set<RestaurantInventory>();
    public DbSet<RestaurantMenuItem> RestaurantMenuItems => Set<RestaurantMenuItem>();
    public DbSet<RecipeItem> RecipeItems => Set<RecipeItem>();
    public DbSet<CustomizationType> CustomizationTypes => Set<CustomizationType>();
    public DbSet<CustomizationTypeItem> CustomizationTypeItems => Set<CustomizationTypeItem>();
    public DbSet<SalesChannel> SalesChannels => Set<SalesChannel>();
    public DbSet<OrderStatus> OrderStatuses => Set<OrderStatus>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderItemComponent> OrderItemComponents => Set<OrderItemComponent>();
    public DbSet<FreightCharge> FreightCharges => Set<FreightCharge>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<PaymentProvider> PaymentProviders => Set<PaymentProvider>();
    public DbSet<AntiFraudAnalysis> AntiFraudAnalyses => Set<AntiFraudAnalysis>();
    public DbSet<PaymentReceipt> PaymentReceipts => Set<PaymentReceipt>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Coupon> Coupons => Set<Coupon>();

    private readonly HashSet<BaseEntity> _physicalDeletes = new(ReferenceEqualityComparer.Instance);
    public void HardDelete(BaseEntity entity)
    {
        _physicalDeletes.Add(entity);
        Remove(entity);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAudit();
        var result = base.SaveChanges(acceptAllChangesOnSuccess);
        _physicalDeletes.Clear();
        return result;
    }

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplyAudit();
        var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        _physicalDeletes.Clear();
        return result;
    }

    private void ApplyAudit()
    {
        ChangeTracker.DetectChanges();
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.Entity is User user && entry.State is EntityState.Added or EntityState.Modified)
            {
                user.Email = user.Email.Trim().ToLowerInvariant();
            }

            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.ModifiedAt = null;
                entry.Entity.DeletedAt = null;
            }
            else if (entry.State == EntityState.Deleted && !_physicalDeletes.Contains(entry.Entity))
            {
                entry.State = EntityState.Modified;
                entry.Entity.DeletedAt = now;
                entry.Entity.ModifiedAt = now;
                entry.Property(x => x.CreatedAt).IsModified = false;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.ModifiedAt = now;
                entry.Property(x => x.CreatedAt).IsModified = false;
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RangoJaDbContext).Assembly);
        foreach (var entity in modelBuilder.Model.GetEntityTypes().Where(x => typeof(BaseEntity).IsAssignableFrom(x.ClrType)))
        {
            foreach (var property in entity.GetProperties().Where(x => x.ClrType == typeof(string) && x.GetMaxLength() is null))
            {
                var limit = property.Name switch
                {
                    "Description" or "Observations" or "Ingredients" or "NutritionalInformation" => 4000,
                    "ReceiptURL" => 2048,
                    "PasswordHash" or "TokenHash" => 1024,
                    "Email" => 320,
                    "Street" or "AdditionalInfo" or "Value" => 500,
                    _ => 200
                };
                property.SetMaxLength(limit);
            }
        }
    }
}
