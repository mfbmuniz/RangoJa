using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;
using static Dapper.SqlMapper;
using Microsoft.EntityFrameworkCore;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class RecipeItemRepository(RangoJaDbContext context) : Repository<RecipeItem>(context), IRecipeItemRepository
{
    public void InsertRange(IEnumerable<TEntity> entities)
    {
        context.Set<TEntity>().AddRange(entities);
    }
}
