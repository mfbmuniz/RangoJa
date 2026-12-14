using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class UserRoleRepository(RangoJaDbContext context) : Repository<UserRole>(context), IUserRoleRepository;
