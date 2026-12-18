using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using Microsoft.EntityFrameworkCore;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class OrderRepository(RangoJaDbContext context) : Repository<Order>(context), IOrderRepository
{
    public async Task<OrderDetailsResponse?> GetDetailsAsync(
        long orderId,
        CancellationToken cancellationToken)
    {
        var order = await context.Orders.AsNoTracking()
            .Include(value => value.Items)
                .ThenInclude(item => item.Components)
            .Include(value => value.Payment)
            .Include(value => value.Delivery)
            .AsSplitQuery()
            .FirstOrDefaultAsync(value => value.Id == orderId, cancellationToken);

        if (order is null)
        {
            return null;
        }

        return new OrderDetailsResponse
        {
            Order = MapOrder(order),
            Items = order.Items.Select(item => new OrderItemDetailsResponse
            {
                Item = new OrderItemResponse
                {
                    Id = item.Id,
                    OrderId = item.OrderId,
                    RestaurantMenuItemId = item.RestaurantMenuItemId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Subtotal = item.Subtotal,
                    Observations = item.Observations,
                    Description = item.Description,
                    CreatedAt = item.CreatedAt,
                    ModifiedAt = item.ModifiedAt,
                    DeletedAt = item.DeletedAt
                },
                Components = item.Components.Select(component => new OrderItemComponentResponse
                {
                    Id = component.Id,
                    OrderItemId = component.OrderItemId,
                    RestaurantMenuItemId = component.RestaurantMenuItemId,
                    Quantity = component.Quantity,
                    UnitPrice = component.UnitPrice,
                    Subtotal = component.Subtotal,
                    Observations = component.Observations,
                    Description = component.Description,
                    CreatedAt = component.CreatedAt,
                    ModifiedAt = component.ModifiedAt,
                    DeletedAt = component.DeletedAt
                }).ToList()
            }).ToList(),
            Payment = order.Payment is null ? null : new PaymentResponse
            {
                Id = order.Payment.Id,
                OrderId = order.Payment.OrderId,
                PaymentProviderId = order.Payment.PaymentProviderId,
                AntiFraudAnalysisId = order.Payment.AntiFraudAnalysisId,
                PaymentReceiptId = order.Payment.PaymentReceiptId,
                Value = order.Payment.Value,
                PaymentDate = order.Payment.PaymentDate,
                Status = order.Payment.Status,
                Observations = order.Payment.Observations,
                Description = order.Payment.Description,
                CreatedAt = order.Payment.CreatedAt,
                ModifiedAt = order.Payment.ModifiedAt,
                DeletedAt = order.Payment.DeletedAt
            },
            Delivery = order.Delivery is null ? null : new DeliveryResponse
            {
                Id = order.Delivery.Id,
                OrderId = order.Delivery.OrderId,
                DeliveryBoyId = order.Delivery.DeliveryBoyId,
                FreightChargeId = order.Delivery.FreightChargeId,
                OriginAddressId = order.Delivery.OriginAddressId,
                DestinationAddressId = order.Delivery.DestinationAddressId,
                FreightValue = order.Delivery.FreightValue,
                DistanceKm = order.Delivery.DistanceKm,
                EstimatedDeliveryMinutes = order.Delivery.EstimatedDeliveryMinutes,
                DeliveryDate = order.Delivery.DeliveryDate,
                DeliveryStatus = order.Delivery.DeliveryStatus,
                IsAuthorized = order.Delivery.IsAuthorized,
                Observations = order.Delivery.Observations,
                Description = order.Delivery.Description,
                CreatedAt = order.Delivery.CreatedAt,
                ModifiedAt = order.Delivery.ModifiedAt,
                DeletedAt = order.Delivery.DeletedAt
            }
        };
    }

    private static OrderResponse MapOrder(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            UserId = order.UserId,
            RestaurantId = order.RestaurantId,
            SalesChannelId = order.SalesChannelId,
            OrderStatusId = order.OrderStatusId,
            OrderUniqueIdentifier = order.OrderUniqueIdentifier,
            OrderDate = order.OrderDate,
            Subtotal = order.Subtotal,
            ServiceTax = order.ServiceTax,
            ServiceAttendanceFee = order.ServiceAttendanceFee,
            DiscountValue = order.DiscountValue,
            TotalPrice = order.TotalPrice,
            Observations = order.Observations,
            Description = order.Description,
            CreatedAt = order.CreatedAt,
            ModifiedAt = order.ModifiedAt,
            DeletedAt = order.DeletedAt
        };
    }
    public async Task<PaginatedResponse<OrderResponse>> SearchAsync(
        OrderFilterRequest filter,
        long? userId,
        long? restaurantId,
        bool history,
        CancellationToken cancellationToken)
    {
        var query = context.Orders.AsNoTracking().AsQueryable();

        if (userId.HasValue)
        {
            query = query.Where(order => order.UserId == userId.Value);
        }

        if (restaurantId.HasValue)
        {
            query = query.Where(order => order.RestaurantId == restaurantId.Value);
        }

        query = history
            ? query.Where(order => order.OrderStatus.Name == "DELIVERED" ||
                                   order.OrderStatus.Name == "CANCELED")
            : query.Where(order => order.OrderStatus.Name != "DELIVERED" &&
                                   order.OrderStatus.Name != "CANCELED");

        if (filter.StartDate.HasValue)
        {
            query = query.Where(order => order.OrderDate >= filter.StartDate.Value);
        }

        if (filter.EndDate.HasValue)
        {
            query = query.Where(order => order.OrderDate <= filter.EndDate.Value);
        }

        if (filter.OrderStatusId.HasValue)
        {
            query = query.Where(order => order.OrderStatusId == filter.OrderStatusId.Value);
        }

        if (filter.SalesChannelId.HasValue)
        {
            query = query.Where(order => order.SalesChannelId == filter.SalesChannelId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.OrderUniqueIdentifier))
        {
            var identifier = filter.OrderUniqueIdentifier.Trim();
            query = query.Where(order => order.OrderUniqueIdentifier.Contains(identifier));
        }

        var count = await query.LongCountAsync(cancellationToken);
        var orders = await query.OrderByDescending(order => order.OrderDate)
            .ThenByDescending(order => order.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(order => new OrderResponse
            {
                Id = order.Id,
                UserId = order.UserId,
                RestaurantId = order.RestaurantId,
                SalesChannelId = order.SalesChannelId,
                OrderStatusId = order.OrderStatusId,
                OrderUniqueIdentifier = order.OrderUniqueIdentifier,
                OrderDate = order.OrderDate,
                Subtotal = order.Subtotal,
                ServiceTax = order.ServiceTax,
                ServiceAttendanceFee = order.ServiceAttendanceFee,
                DiscountValue = order.DiscountValue,
                TotalPrice = order.TotalPrice,
                Observations = order.Observations,
                Description = order.Description,
                CreatedAt = order.CreatedAt,
                ModifiedAt = order.ModifiedAt,
                DeletedAt = order.DeletedAt
            }).ToListAsync(cancellationToken);

        return new PaginatedResponse<OrderResponse>
        {
            Items = orders,
            TotalCount = count,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }
}
