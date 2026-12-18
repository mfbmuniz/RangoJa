using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;
using Microsoft.EntityFrameworkCore;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class RecipeItemRepository(RangoJaDbContext context): Repository<RecipeItem>(context), IRecipeItemRepository
{
    public void InsertRange(IEnumerable<RecipeItem> entities)
    {
        context.Set<RecipeItem>().AddRange(entities);
    }
}
