using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace RangoJa.Infrastructure.Persistence.Migrations;
/// <inheritdoc/>
public partial class _20261216193251_AddCustomizationGroups : Migration
{
    /// <inheritdoc/>
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "CustomizationType", table: "RestaurantMenuItems");
        migrationBuilder.CreateTable(name: "CustomizationTypes", columns: table => new { Id = table.Column<long>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true), Code = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false), Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true), CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false), ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true), DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true) }, constraints: table =>
        {
            table.PrimaryKey("PK_CustomizationTypes", x => x.Id);
        });
        migrationBuilder.CreateTable(name: "CustomizationTypeItems", columns: table => new { Id = table.Column<long>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true), RestaurantMenuItemId = table.Column<long>(type: "INTEGER", nullable: false), CustomizationTypeId = table.Column<long>(type: "INTEGER", nullable: false), Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true), CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false), ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true), DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true) }, constraints: table =>
        {
            table.PrimaryKey("PK_CustomizationTypeItems", x => x.Id);
            table.ForeignKey(name: "FK_CustomizationTypeItems_CustomizationTypes_CustomizationTypeId", column: x => x.CustomizationTypeId, principalTable: "CustomizationTypes", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            table.ForeignKey(name: "FK_CustomizationTypeItems_RestaurantMenuItems_RestaurantMenuItemId", column: x => x.RestaurantMenuItemId, principalTable: "RestaurantMenuItems", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        });
        migrationBuilder.CreateIndex(name: "IX_CustomizationTypeItems_CustomizationTypeId", table: "CustomizationTypeItems", column: "CustomizationTypeId");
        migrationBuilder.CreateIndex(name: "IX_CustomizationTypeItems_RestaurantMenuItemId_CustomizationTypeId", table: "CustomizationTypeItems", columns: new[] { "RestaurantMenuItemId", "CustomizationTypeId" }, unique: true, filter: "\"DeletedAt\" IS NULL");
        migrationBuilder.CreateIndex(name: "IX_CustomizationTypes_Code", table: "CustomizationTypes", column: "Code", unique: true);
    }

    /// <inheritdoc/>
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "CustomizationTypeItems");
        migrationBuilder.DropTable(name: "CustomizationTypes");
        migrationBuilder.AddColumn<int>(name: "CustomizationType", table: "RestaurantMenuItems", type: "INTEGER", nullable: true);
    }
}
