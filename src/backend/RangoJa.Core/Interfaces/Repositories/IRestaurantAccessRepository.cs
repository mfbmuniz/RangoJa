namespace RangoJa.Core.Interfaces.Repositories;

public interface IRestaurantAccessRepository
{
    Task<bool> IsAdministratorAsync(long userId, CancellationToken cancellationToken);
    Task<bool> IsOwnerAsync(long restaurantId, long userId, CancellationToken cancellationToken);
    Task<bool> CanManageAsync(long restaurantId, long userId, CancellationToken cancellationToken);
}
