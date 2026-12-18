namespace RangoJa.Domain.Entities;

public partial class PermissionRole
{
    public Role Role { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}

public partial class Role
{
    public ICollection<PermissionRole> PermissionRoles { get; set; } = new List<PermissionRole>();
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

public partial class Permission
{
    public ICollection<PermissionRole> PermissionRoles { get; set; } = new List<PermissionRole>();
}

public partial class UserRole
{
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}

public partial class User
{
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<UserConfiguration> Configurations { get; set; } = new List<UserConfiguration>();
    public ICollection<UserToken> Tokens { get; set; } = new List<UserToken>();
    public ICollection<UserAddress> UserAddresses { get; set; } = new List<UserAddress>();
    public ICollection<UserPhone> UserPhones { get; set; } = new List<UserPhone>();
    public ICollection<RestaurantOwner> RestaurantOwners { get; set; } = new List<RestaurantOwner>();
    public ICollection<RestaurantEmployee> RestaurantEmployees { get; set; } = new List<RestaurantEmployee>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}

public partial class UserConfiguration
{
    public User User { get; set; } = null!;
}

public partial class UserToken
{
    public User User { get; set; } = null!;
}

public partial class State
{
    public Country Country { get; set; } = null!;
    public ICollection<City> Cities { get; set; } = new List<City>();
}

public partial class Country
{
    public ICollection<State> States { get; set; } = new List<State>();
}

public partial class City
{
    public State State { get; set; } = null!;
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
}

public partial class Address
{
    public City City { get; set; } = null!;
    public ICollection<UserAddress> UserAddresses { get; set; } = new List<UserAddress>();
    public ICollection<RestaurantAddress> RestaurantAddresses { get; set; } = new List<RestaurantAddress>();
    public ICollection<Delivery> OriginDeliveries { get; set; } = new List<Delivery>();
    public ICollection<Delivery> DestinationDeliveries { get; set; } = new List<Delivery>();
}

public partial class UserAddress
{
    public User User { get; set; } = null!;
    public Address Address { get; set; } = null!;
}

public partial class UserPhone
{
    public User User { get; set; } = null!;
    public Phone Phone { get; set; } = null!;
}

public partial class Phone
{
    public ICollection<UserPhone> UserPhones { get; set; } = new List<UserPhone>();
    public ICollection<RestaurantPhone> RestaurantPhones { get; set; } = new List<RestaurantPhone>();
}

public partial class RestaurantOwner
{
    public Restaurant Restaurant { get; set; } = null!;
    public User User { get; set; } = null!;
}

public partial class Restaurant
{
    public ICollection<RestaurantOwner> Owners { get; set; } = new List<RestaurantOwner>();
    public ICollection<RestaurantEmployee> Employees { get; set; } = new List<RestaurantEmployee>();
    public ICollection<RestaurantAddress> RestaurantAddresses { get; set; } = new List<RestaurantAddress>();
    public ICollection<RestaurantPhone> RestaurantPhones { get; set; } = new List<RestaurantPhone>();
    public ICollection<RestaurantCategory> RestaurantCategories { get; set; } = new List<RestaurantCategory>();
    public ICollection<RestaurantMenu> Menus { get; set; } = new List<RestaurantMenu>();
    public ICollection<RestaurantInventory> Inventory { get; set; } = new List<RestaurantInventory>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

public partial class RestaurantEmployee
{
    public Restaurant Restaurant { get; set; } = null!;
    public User User { get; set; } = null!;
}

public partial class RestaurantAddress
{
    public Restaurant Restaurant { get; set; } = null!;
    public Address Address { get; set; } = null!;
}

public partial class RestaurantPhone
{
    public Restaurant Restaurant { get; set; } = null!;
    public Phone Phone { get; set; } = null!;
}

public partial class RestaurantCategory
{
    public Restaurant Restaurant { get; set; } = null!;
    public Category Category { get; set; } = null!;
}

public partial class Category
{
    public ICollection<RestaurantCategory> RestaurantCategories { get; set; } = new List<RestaurantCategory>();
    public ICollection<RestaurantMenuItem> MenuItems { get; set; } = new List<RestaurantMenuItem>();
}

public partial class RestaurantMenu
{
    public Restaurant Restaurant { get; set; } = null!;
    public ICollection<RestaurantMenuItem> Items { get; set; } = new List<RestaurantMenuItem>();
}

public partial class RestaurantInventory
{
    public Restaurant Restaurant { get; set; } = null!;
    public ICollection<RestaurantMenuItem> MenuItems { get; set; } = new List<RestaurantMenuItem>();
}

public partial class RestaurantMenuItem
{
    public RestaurantMenu RestaurantMenu { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public RestaurantInventory? Inventory
    {
        get; set;
    }
    public ICollection<RecipeItem> RecipeIngredients { get; set; } = new List<RecipeItem>();
    public ICollection<RecipeItem> IngredientInRecipes { get; set; } = new List<RecipeItem>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<OrderItemComponent> OrderItemComponents { get; set; } = new List<OrderItemComponent>();
}

public partial class RecipeItem
{
    public RestaurantMenuItem MenuItem { get; set; } = null!;
    public RestaurantMenuItem IngredientItem { get; set; } = null!;
}

public partial class Order
{
    public User User { get; set; } = null!;
    public Restaurant Restaurant { get; set; } = null!;
    public SalesChannel SalesChannel { get; set; } = null!;
    public OrderStatus OrderStatus { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public Delivery? Delivery
    {
        get; set;
    }
    public Payment? Payment
    {
        get; set;
    }
}

public partial class SalesChannel
{
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

public partial class OrderStatus
{
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}

public partial class OrderItem
{
    public Order Order { get; set; } = null!;
    public RestaurantMenuItem RestaurantMenuItem { get; set; } = null!;
    public ICollection<OrderItemComponent> Components { get; set; } = new List<OrderItemComponent>();
}

public partial class OrderItemComponent
{
    public OrderItem OrderItem { get; set; } = null!;
    public RestaurantMenuItem RestaurantMenuItem { get; set; } = null!;
}

public partial class Delivery
{
    public Order Order { get; set; } = null!;
    public User? DeliveryBoy
    {
        get; set;
    }
    public FreightCharge FreightCharge { get; set; } = null!;
    public Address OriginAddress { get; set; } = null!;
    public Address DestinationAddress { get; set; } = null!;
}

public partial class FreightCharge
{
    public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}

public partial class Payment
{
    public Order Order { get; set; } = null!;
    public PaymentProvider PaymentProvider { get; set; } = null!;
    public AntiFraudAnalysis? AntiFraudAnalysis
    {
        get; set;
    }
    public PaymentReceipt? PaymentReceipt
    {
        get; set;
    }
}

public partial class PaymentProvider
{
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

public partial class AntiFraudAnalysis
{
    public Payment? Payment
    {
        get; set;
    }
}

public partial class PaymentReceipt
{
    public Payment? Payment
    {
        get; set;
    }
}
