using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Core.Interfaces.Services;
using RangoJa.Domain.Entities;
using System.Diagnostics.CodeAnalysis;

namespace RangoJa.Core.Services;

public sealed class RestaurantService : IRestaurantService
{
    private readonly IRestaurantRepository restaurants;
    private readonly IAddressService addresses;
    private readonly IPhoneService phones;
    private readonly IContactLinks links;
    private readonly IUnitOfWork work;
    private readonly IRestaurantAccessRepository access;
    private readonly IRestaurantOwnerRepository owners;
    private readonly IRestaurantEmployeeRepository employees;
    private readonly IUserRepository users;
    private readonly IAccountService accounts;

    public RestaurantService(
        IRestaurantRepository restaurants,
        IAddressService addresses,
        IPhoneService phones,
        IContactLinks links,
        IUnitOfWork work,
        IRestaurantAccessRepository access,
        IRestaurantOwnerRepository owners,
        IRestaurantEmployeeRepository employees,
        IUserRepository users,
        IAccountService accounts)
    {
        this.restaurants = restaurants;
        this.addresses = addresses;
        this.phones = phones;
        this.links = links;
        this.work = work;
        this.access = access;
        this.owners = owners;
        this.employees = employees;
        this.users = users;
        this.accounts = accounts;
    }
    private static RestaurantResponse Map(Restaurant x)
    {
        return new()
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            RestaurantStatus = x.RestaurantStatus,
            CreatedAt = x.CreatedAt,
            ModifiedAt = x.ModifiedAt,
            DeletedAt = x.DeletedAt
        };
    }

    public async Task<IReadOnlyList<RestaurantResponse>> GetAllAsync()
    {
        var result = new List<RestaurantResponse>();
        foreach (var x in await restaurants.GetAllAsync())
        {
            result.Add((await GetAsync(x.Id))!);
        }

        return result;
    }

    public async Task<RestaurantResponse?> GetAsync(long id)
    {
        var x = await restaurants.GetByIdAsync(id);
        if (x is null)
        {
            return null;
        }

        var response = Map(x);
        (response.Addresses, response.Phones) = await links.ReadAsync(id, true);
        return response;
    }

    public Task<long> CreateAsync(CreateRestaurantRequest request)
    {
        return work.ExecuteAsync(async () =>
        {
            if (request.Addresses is not { Count: > 0 } || request.Phones is not { Count: > 0 })
            {
                throw new ArgumentException("Restaurante exige endereço e telefone.");
            }

            if (!Enum.IsDefined(request.RestaurantStatus))
            {
                throw new ArgumentException("Status inválido.");
            }

            var a = await addresses.ResolveAsync(request.Addresses);
            var p = await phones.ResolveAsync(request.Phones);
            var restaurant = new Restaurant

            {
                Name = request.Name.Trim(),
                Description = request.Description,
                RestaurantStatus = request.RestaurantStatus
            };
            restaurants.Insert(restaurant);
            await work.SaveAsync();
            await links.SetRestaurantAsync(restaurant.Id, a, p);
            return restaurant.Id;
        });
    }

    public async Task<bool> UpdateAsync(long id, UpdateRestaurantRequest request)
    {
        var restaurant = await restaurants.GetByIdAsync(id);
        if (restaurant is null)
        {
            return false;
        }

        return await work.ExecuteAsync(async () =>
        {
            if (request.Addresses is { Count: 0 } || request.Phones is { Count: 0 })
            {
                throw new ArgumentException("Restaurante exige endereço e telefone.");
            }

            if (!Enum.IsDefined(request.RestaurantStatus))
            {
                throw new ArgumentException("Status inválido.");
            }

            var a = request.Addresses is null ? null : await addresses.ResolveAsync(request.Addresses);
            var p = request.Phones is null ? null : await phones.ResolveAsync(request.Phones);
            restaurant.Name = request.Name.Trim();
            restaurant.Description = request.Description;
            restaurant.RestaurantStatus = request.RestaurantStatus;
            restaurants.Update(restaurant);
            await work.SaveAsync();
            await links.SetRestaurantAsync(id, a, p);
            return true;
        });
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var restaurant = await restaurants.GetByIdAsync(id);
        if (restaurant is null)
        {
            return false;
        }

        restaurants.SoftDelete(restaurant);
        await work.SaveAsync();
        return true;
    }

    public async Task<PaginatedResponse<RestaurantResponse>> GetAvailableAsync(
        RestaurantFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        return await SearchRestaurantsAsync(filter, callerUserId, false, cancellationToken);
    }

    public async Task<PaginatedResponse<RestaurantResponse>> GetMineAsync(
        RestaurantFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        return await SearchRestaurantsAsync(filter, callerUserId, true, cancellationToken);
    }

    private async Task<PaginatedResponse<RestaurantResponse>> SearchRestaurantsAsync(
        RestaurantFilterRequest filter, long callerUserId, bool onlyMine,
        CancellationToken cancellationToken)
    {
        var isAdministrator = await access.IsAdministratorAsync(callerUserId, cancellationToken);
        var staff = await access.HasRoleAsync(callerUserId, "RESTAURANTOWNER", cancellationToken) ||
            await access.HasRoleAsync(callerUserId, "RESTAURANTEMPLOYEE", cancellationToken) ||
            await access.HasRoleAsync(callerUserId, "TECHSUPPORT", cancellationToken);
        var all = await restaurants.GetAllAsync(cancellationToken: cancellationToken);
        var visible = all.AsEnumerable();

        if (!isAdministrator && (staff || onlyMine))
        {
            var ownedIds = (await owners.GetAllAsync(cancellationToken: cancellationToken))
                .Where(link => link.UserId == callerUserId).Select(link => link.RestaurantId);
            var employedIds = (await employees.GetAllAsync(cancellationToken: cancellationToken))
                .Where(link => link.UserId == callerUserId).Select(link => link.RestaurantId);
            var ids = ownedIds.Concat(employedIds).ToHashSet();
            visible = visible.Where(restaurant => ids.Contains(restaurant.Id));
        }
        if (!isAdministrator)
            visible = visible.Where(restaurant => restaurant.RestaurantStatus == RangoJa.Domain.Enums.RestaurantStatus.Active);
        if (filter.RestaurantStatus.HasValue)
            visible = visible.Where(restaurant => restaurant.RestaurantStatus == filter.RestaurantStatus.Value);
        if (!string.IsNullOrWhiteSpace(filter.Name))
            visible = visible.Where(restaurant => restaurant.Name.Contains(
                filter.Name.Trim(), StringComparison.OrdinalIgnoreCase));

        var ordered = visible.OrderBy(restaurant => restaurant.Name).ThenBy(restaurant => restaurant.Id).ToList();
        var result = new List<RestaurantResponse>();
        foreach (var restaurant in ordered.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize))
            result.Add((await GetAsync(restaurant.Id))!);
        return new PaginatedResponse<RestaurantResponse>
        {
            Items = result,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalCount = ordered.Count
        };
    }

    public async Task<IReadOnlyList<RestaurantOwnerResponse>> GetOwnersAsync(
        long restaurantId,
        PaginationRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireRestaurantAccessAsync(restaurantId, callerUserId, false, cancellationToken);
        return (await owners.GetAllAsync(cancellationToken: cancellationToken))
            .Where(link => link.RestaurantId == restaurantId)
            .OrderBy(link => link.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(MapOwner).ToList();
    }

    public async Task<RestaurantOwnerDetailsResponse> GetOwnerAsync(
        long restaurantId,
        long userId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireRestaurantAccessAsync(restaurantId, callerUserId, false, cancellationToken);
        var link = (await owners.GetAllAsync(cancellationToken: cancellationToken))
            .FirstOrDefault(owner => owner.RestaurantId == restaurantId && owner.UserId == userId);
        if (link is null)
            throw new KeyNotFoundException("Proprietário não encontrado neste restaurante.");
        return new RestaurantOwnerDetailsResponse
        {
            Link = MapOwner(link),
            User = await GetUserSummaryAsync(userId, cancellationToken)
        };
    }

    public async Task<RestaurantOwnerResponse> AssignOwnerAsync(
        long restaurantId,
        AssignRestaurantOwnerRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireRestaurantAccessAsync(restaurantId, callerUserId, true, cancellationToken);
        await GetUserSummaryAsync(request.UserId, cancellationToken);
        if ((await owners.GetAllAsync(cancellationToken: cancellationToken))
            .Any(link => link.RestaurantId == restaurantId && link.UserId == request.UserId))
            throw new InvalidOperationException("Usuário já é proprietário deste restaurante.");

        return await work.ExecuteAsync(async () =>
        {
            var link = new RestaurantOwner { RestaurantId = restaurantId, UserId = request.UserId };
            owners.Insert(link);
            await work.SaveAsync();
            var error = await accounts.AssignRoleAsync(request.UserId, "RESTAURANTOWNER");
            if (error is not null)
                throw new ArgumentException(error);
            return MapOwner(link);
        });
    }

    public async Task<IReadOnlyList<RestaurantEmployeeResponse>> GetEmployeesAsync(
        long restaurantId,
        PaginationRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireRestaurantAccessAsync(restaurantId, callerUserId, false, cancellationToken);
        return (await employees.GetAllAsync(cancellationToken: cancellationToken))
            .Where(link => link.RestaurantId == restaurantId)
            .OrderBy(link => link.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(MapEmployee).ToList();
    }

    public async Task<RestaurantEmployeeDetailsResponse> GetEmployeeAsync(
        long restaurantId,
        long userId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireRestaurantAccessAsync(restaurantId, callerUserId, false, cancellationToken);
        var link = (await employees.GetAllAsync(cancellationToken: cancellationToken))
            .FirstOrDefault(employee => employee.RestaurantId == restaurantId && employee.UserId == userId);
        if (link is null)
            throw new KeyNotFoundException("Funcionário não encontrado neste restaurante.");
        return new RestaurantEmployeeDetailsResponse
        {
            Link = MapEmployee(link),
            User = await GetUserSummaryAsync(userId, cancellationToken)
        };
    }

    public async Task<RestaurantEmployeeResponse> AssignEmployeeAsync(
        long restaurantId,
        AssignRestaurantEmployeeRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireRestaurantAccessAsync(restaurantId, callerUserId, true, cancellationToken);
        await GetUserSummaryAsync(request.UserId, cancellationToken);
        if ((await employees.GetAllAsync(cancellationToken: cancellationToken))
            .Any(link => link.RestaurantId == restaurantId && link.UserId == request.UserId))
            throw new InvalidOperationException("Usuário já é funcionário deste restaurante.");
        return await work.ExecuteAsync(async () =>
        {
            var link = new RestaurantEmployee { RestaurantId = restaurantId, UserId = request.UserId };
            employees.Insert(link);
            await work.SaveAsync();
            var error = await accounts.AssignRoleAsync(request.UserId, "RESTAURANTEMPLOYEE");
            if (error is not null)
                throw new ArgumentException(error);
            return MapEmployee(link);
        });
    }

    public async Task<RestaurantEmployeeDetailsResponse> CreateEmployeeAsync(
        long restaurantId,
        CreateRestaurantEmployeeUserRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireRestaurantAccessAsync(restaurantId, callerUserId, true, cancellationToken);
        return await work.ExecuteAsync(async () =>
        {
            var registration = await accounts.RegisterAsync(new CreateUserRequest
            {
                Name = request.Name,
                Email = request.Email,
                Password = request.Password,
                Description = request.Description,
                Addresses = request.Addresses,
                Phones = request.Phones
            });
            if (registration.User is null)
                throw new ArgumentException(registration.Error ?? "Não foi possível criar o usuário.");

            var link = new RestaurantEmployee
            {
                RestaurantId = restaurantId,
                UserId = registration.User.Id
            };
            employees.Insert(link);
            await work.SaveAsync();
            var error = await accounts.AssignRoleAsync(link.UserId, "RESTAURANTEMPLOYEE");
            if (error is not null)
                throw new ArgumentException(error);
            return new RestaurantEmployeeDetailsResponse
            {
                Link = MapEmployee(link),
                User = new UserSummaryResponse
                {
                    Id = registration.User.Id,
                    Name = registration.User.Name,
                    Email = registration.User.Email
                }
            };
        });
    }

    public async Task<RestaurantEmployeeDetailsResponse> UpdateEmployeeAsync(
        long restaurantId,
        long userId,
        UpdateRestaurantEmployeeRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireRestaurantAccessAsync(restaurantId, callerUserId, true, cancellationToken);
        var link = (await employees.GetAllAsync(cancellationToken: cancellationToken))
            .FirstOrDefault(employee => employee.RestaurantId == restaurantId && employee.UserId == userId);
        if (link is null)
            throw new KeyNotFoundException("Funcionário não encontrado neste restaurante.");
        var user = await users.GetByIdAsync(userId, cancellationToken: cancellationToken);
        if (user is null)
            throw new KeyNotFoundException("Usuário não encontrado.");
        var updated = await accounts.UpdateUserAsync(userId, new UpdateUserRequest
        {
            Name = request.Name,
            Email = request.Email,
            Description = request.Description,
            Addresses = request.Addresses,
            Phones = request.Phones,
            UserStatus = user.UserStatus
        }, false);
        if (updated.User is null)
            throw new ArgumentException(updated.Error ?? "Não foi possível atualizar o funcionário.");
        return new RestaurantEmployeeDetailsResponse
        {
            Link = MapEmployee(link),
            User = new UserSummaryResponse
            {
                Id = updated.User.Id,
                Name = updated.User.Name,
                Email = updated.User.Email
            }
        };
    }

    private async Task RequireRestaurantAccessAsync(
        long restaurantId, long callerUserId, bool ownerOnly, CancellationToken cancellationToken)
    {
        if (await restaurants.GetByIdAsync(restaurantId, cancellationToken: cancellationToken) is null)
            throw new KeyNotFoundException("Restaurante não encontrado.");
        var allowed = ownerOnly
            ? await access.IsAdministratorAsync(callerUserId, cancellationToken) ||
                await access.IsOwnerAsync(restaurantId, callerUserId, cancellationToken)
            : await access.CanManageAsync(restaurantId, callerUserId, cancellationToken);
        if (!allowed)
            throw new UnauthorizedAccessException("Acesso não autorizado ao restaurante.");
    }

    private async Task<UserSummaryResponse> GetUserSummaryAsync(long userId, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(userId, cancellationToken: cancellationToken);
        if (user is null)
            throw new KeyNotFoundException("Usuário não encontrado.");
        return new UserSummaryResponse { Id = user.Id, Name = user.Name, Email = user.Email };
    }

    private static RestaurantOwnerResponse MapOwner(RestaurantOwner link)
    {
        return new RestaurantOwnerResponse
        {
            Id = link.Id,
            RestaurantId = link.RestaurantId,
            UserId = link.UserId,
            Description = link.Description,
            CreatedAt = link.CreatedAt,
            ModifiedAt = link.ModifiedAt,
            DeletedAt = link.DeletedAt
        };
    }

    private static RestaurantEmployeeResponse MapEmployee(RestaurantEmployee link)
    {
        return new RestaurantEmployeeResponse
        {
            Id = link.Id,
            RestaurantId = link.RestaurantId,
            UserId = link.UserId,
            Description = link.Description,
            CreatedAt = link.CreatedAt,
            ModifiedAt = link.ModifiedAt,
            DeletedAt = link.DeletedAt
        };
    }
}
