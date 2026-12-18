using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;
using Microsoft.EntityFrameworkCore;
namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class RestaurantPhoneRepository(RangoJaDbContext context) : Repository<RestaurantPhone>(context), IRestaurantPhoneRepository
{
}
