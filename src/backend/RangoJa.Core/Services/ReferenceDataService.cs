using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Core.Interfaces.Services;
using RangoJa.Domain.Enums;

namespace RangoJa.Core.Services;

public sealed class ReferenceDataService : IReferenceDataService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IOrderStatusRepository _orderStatusRepository;

    public ReferenceDataService(
        ICategoryRepository categoryRepository,
        IOrderStatusRepository orderStatusRepository)
    {
        _categoryRepository = categoryRepository;
        _orderStatusRepository = orderStatusRepository;
    }

    public async Task<IReadOnlyList<CategoryResponse>> GetCategoriesAsync(
        long callerUserId,
        CancellationToken cancellationToken)
    {
        var categories = await _categoryRepository.GetAllAsync(
            cancellationToken: cancellationToken);

        return categories.Select(category => new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            CreatedAt = category.CreatedAt,
            ModifiedAt = category.ModifiedAt,
            DeletedAt = category.DeletedAt
        }).ToList();
    }

    public Task<IReadOnlyList<EnumOptionResponse>> GetMeasurementUnitsAsync(
        long callerUserId,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(ToOptions<MeasurementUnit>());
    }

    public Task<IReadOnlyList<EnumOptionResponse>> GetMenuItemTypesAsync(
        long callerUserId,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(ToOptions<MenuItemType>());
    }

    public async Task<IReadOnlyList<OrderStatusResponse>> GetOrderStatusesAsync(
        long callerUserId,
        CancellationToken cancellationToken)
    {
        var statuses = await _orderStatusRepository.GetAllAsync(
            cancellationToken: cancellationToken);

        return statuses.Select(status => new OrderStatusResponse
        {
            Id = status.Id,
            Name = status.Name,
            CreatedAt = status.CreatedAt,
            ModifiedAt = status.ModifiedAt,
            DeletedAt = status.DeletedAt
        }).ToList();
    }

    public Task<IReadOnlyList<EnumOptionResponse>> GetPaymentStatusesAsync(
        long callerUserId,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(ToOptions<PaymentStatus>());
    }

    private static IReadOnlyList<EnumOptionResponse> ToOptions<TEnum>()
        where TEnum : struct, Enum
    {
        return Enum.GetValues<TEnum>()
            .Select(value => new EnumOptionResponse
            {
                Value = Convert.ToInt32(value),
                Name = value.ToString()
            })
            .ToList();
    }
}
