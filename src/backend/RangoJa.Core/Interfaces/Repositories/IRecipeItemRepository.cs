using RangoJa.Domain.Entities;

namespace RangoJa.Core.Interfaces.Repositories;

public interface IRecipeItemRepository : IRepository<RecipeItem>
{
    public void InsertRange(IEnumerable<RecipeItem> entities);
}
