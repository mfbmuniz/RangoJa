using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RangoJa.Domain.Entities;

namespace RangoJa.Infrastructure.Persistence.Configurations;

public sealed class RecipeItemConfiguration : IEntityTypeConfiguration<RecipeItem>
{
    public void Configure(EntityTypeBuilder<RecipeItem> builder)
    {
        builder.ToTable("RecipeItems");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.HasQueryFilter(x => x.DeletedAt == null);
        builder.HasOne(x => x.MenuItem).WithMany(x => x.RecipeIngredients).HasForeignKey(x => x.MenuItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.IngredientItem).WithMany(x => x.IngredientInRecipes)
            .HasForeignKey(x => x.IngredientItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.MenuItemId, x.IngredientItemId }).IsUnique()
            .HasFilter("\"DeletedAt\" IS NULL");
        builder.ToTable(t => t.HasCheckConstraint("CK_RecipeItems_1", "CAST(Quantity AS REAL) > 0"));
        builder.ToTable(t => t.HasCheckConstraint("CK_RecipeItems_2", "MenuItemId <> IngredientItemId"));
    }
}
