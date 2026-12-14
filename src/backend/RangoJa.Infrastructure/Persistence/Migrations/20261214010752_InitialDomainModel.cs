using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RangoJa.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261214010752_InitialDomainModel : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AntiFraudAnalyses",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Result = table.Column<int>(type: "INTEGER", nullable: false),
                Score = table.Column<decimal>(type: "TEXT", nullable: false),
                Observations = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AntiFraudAnalyses", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Countries",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Acronym = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Countries", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Coupons",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Code = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                DiscountType = table.Column<int>(type: "INTEGER", nullable: false),
                DiscountValue = table.Column<decimal>(type: "TEXT", nullable: false),
                MinimumOrderValue = table.Column<decimal>(type: "TEXT", nullable: true),
                MaximumDiscountValue = table.Column<decimal>(type: "TEXT", nullable: true),
                StartDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                EndDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Coupons", x => x.Id);
                table.CheckConstraint("CK_Coupons_Amounts", "CAST(DiscountValue AS REAL) >= 0 AND (MinimumOrderValue IS NULL OR CAST(MinimumOrderValue AS REAL) >= 0) AND (MaximumDiscountValue IS NULL OR CAST(MaximumDiscountValue AS REAL) >= 0)");
            });

        migrationBuilder.CreateTable(
            name: "FreightCharges",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                TaxName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                BaseValue = table.Column<decimal>(type: "TEXT", nullable: false),
                DeliveryRadius = table.Column<decimal>(type: "TEXT", nullable: false),
                DeliveryType = table.Column<int>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FreightCharges", x => x.Id);
                table.CheckConstraint("CK_FreightCharges_1", "CAST(BaseValue AS REAL) >= 0 AND CAST(DeliveryRadius AS REAL) >= 0");
            });

        migrationBuilder.CreateTable(
            name: "GlobalConfigurations",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ServiceTax = table.Column<decimal>(type: "TEXT", nullable: false),
                MaxDeliveryRadius = table.Column<decimal>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GlobalConfigurations", x => x.Id);
                table.CheckConstraint("CK_GlobalConfigurations_1", "CAST(ServiceTax AS REAL) >= 0");
                table.CheckConstraint("CK_GlobalConfigurations_2", "CAST(MaxDeliveryRadius AS REAL) > 0");
            });

        migrationBuilder.CreateTable(
            name: "OrderStatuses",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderStatuses", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PaymentProviders",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PaymentProviders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PaymentReceipts",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ReceiptCode = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                ReceiptURL = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: true),
                IssuedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PaymentReceipts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Permissions",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Code = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Permissions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Phones",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Number = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Type = table.Column<int>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Phones", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Restaurants",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                RestaurantStatus = table.Column<int>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Restaurants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Roles",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Roles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SalesChannels",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalesChannels", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Email = table.Column<string>(type: "TEXT", maxLength: 320, nullable: false, collation: "NOCASE"),
                PasswordHash = table.Column<string>(type: "TEXT", maxLength: 1024, nullable: false),
                UserStatus = table.Column<int>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "States",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                CountryId = table.Column<long>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Acronym = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_States", x => x.Id);
                table.ForeignKey(
                    name: "FK_States_Countries_CountryId",
                    column: x => x.CountryId,
                    principalTable: "Countries",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RestaurantCategories",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RestaurantId = table.Column<long>(type: "INTEGER", nullable: false),
                CategoryId = table.Column<long>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RestaurantCategories", x => x.Id);
                table.ForeignKey(
                    name: "FK_RestaurantCategories_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RestaurantCategories_Restaurants_RestaurantId",
                    column: x => x.RestaurantId,
                    principalTable: "Restaurants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RestaurantInventory",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RestaurantId = table.Column<long>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                CurrentQuantity = table.Column<decimal>(type: "TEXT", nullable: false),
                MinimumQuantity = table.Column<decimal>(type: "TEXT", nullable: false),
                ReservedQuantity = table.Column<decimal>(type: "TEXT", nullable: false, defaultValue: 0m),
                MeasurementUnit = table.Column<int>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RestaurantInventory", x => x.Id);
                table.CheckConstraint("CK_RestaurantInventory_1", "CAST(CurrentQuantity AS REAL) >= 0 AND CAST(MinimumQuantity AS REAL) >= 0 AND CAST(ReservedQuantity AS REAL) >= 0 AND CAST(ReservedQuantity AS REAL) <= CAST(CurrentQuantity AS REAL)");
                table.ForeignKey(
                    name: "FK_RestaurantInventory_Restaurants_RestaurantId",
                    column: x => x.RestaurantId,
                    principalTable: "Restaurants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RestaurantMenus",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RestaurantId = table.Column<long>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                StartMenuDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                EndMenuDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                MenuStatus = table.Column<int>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RestaurantMenus", x => x.Id);
                table.ForeignKey(
                    name: "FK_RestaurantMenus_Restaurants_RestaurantId",
                    column: x => x.RestaurantId,
                    principalTable: "Restaurants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RestaurantPhones",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RestaurantId = table.Column<long>(type: "INTEGER", nullable: false),
                PhoneId = table.Column<long>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RestaurantPhones", x => x.Id);
                table.ForeignKey(
                    name: "FK_RestaurantPhones_Phones_PhoneId",
                    column: x => x.PhoneId,
                    principalTable: "Phones",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RestaurantPhones_Restaurants_RestaurantId",
                    column: x => x.RestaurantId,
                    principalTable: "Restaurants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PermissionRoles",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RoleId = table.Column<long>(type: "INTEGER", nullable: false),
                PermissionId = table.Column<long>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PermissionRoles", x => x.Id);
                table.ForeignKey(
                    name: "FK_PermissionRoles_Permissions_PermissionId",
                    column: x => x.PermissionId,
                    principalTable: "Permissions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PermissionRoles_Roles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<long>(type: "INTEGER", nullable: false),
                RestaurantId = table.Column<long>(type: "INTEGER", nullable: false),
                SalesChannelId = table.Column<long>(type: "INTEGER", nullable: false),
                OrderStatusId = table.Column<long>(type: "INTEGER", nullable: false),
                OrderUniqueIdentifier = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                OrderDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                Subtotal = table.Column<decimal>(type: "TEXT", nullable: false),
                ServiceTax = table.Column<decimal>(type: "TEXT", nullable: false),
                ServiceAttendanceFee = table.Column<decimal>(type: "TEXT", nullable: false),
                DiscountValue = table.Column<decimal>(type: "TEXT", nullable: false),
                TotalPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                Observations = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.Id);
                table.CheckConstraint("CK_Orders_Amounts", "CAST(Subtotal AS REAL) >= 0 AND CAST(ServiceTax AS REAL) >= 0 AND CAST(ServiceAttendanceFee AS REAL) >= 0 AND CAST(DiscountValue AS REAL) >= 0 AND CAST(TotalPrice AS REAL) >= 0");
                table.ForeignKey(
                    name: "FK_Orders_OrderStatuses_OrderStatusId",
                    column: x => x.OrderStatusId,
                    principalTable: "OrderStatuses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Orders_Restaurants_RestaurantId",
                    column: x => x.RestaurantId,
                    principalTable: "Restaurants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Orders_SalesChannels_SalesChannelId",
                    column: x => x.SalesChannelId,
                    principalTable: "SalesChannels",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Orders_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RestaurantEmployees",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RestaurantId = table.Column<long>(type: "INTEGER", nullable: false),
                UserId = table.Column<long>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RestaurantEmployees", x => x.Id);
                table.ForeignKey(
                    name: "FK_RestaurantEmployees_Restaurants_RestaurantId",
                    column: x => x.RestaurantId,
                    principalTable: "Restaurants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RestaurantEmployees_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RestaurantOwners",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RestaurantId = table.Column<long>(type: "INTEGER", nullable: false),
                UserId = table.Column<long>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RestaurantOwners", x => x.Id);
                table.ForeignKey(
                    name: "FK_RestaurantOwners_Restaurants_RestaurantId",
                    column: x => x.RestaurantId,
                    principalTable: "Restaurants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RestaurantOwners_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "UserConfigurations",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<long>(type: "INTEGER", nullable: false),
                Key = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Value = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserConfigurations", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserConfigurations_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "UserPhones",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<long>(type: "INTEGER", nullable: false),
                PhoneId = table.Column<long>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserPhones", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserPhones_Phones_PhoneId",
                    column: x => x.PhoneId,
                    principalTable: "Phones",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_UserPhones_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "UserRoles",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<long>(type: "INTEGER", nullable: false),
                RoleId = table.Column<long>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserRoles", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserRoles_Roles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_UserRoles_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "UserTokens",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<long>(type: "INTEGER", nullable: false),
                TokenHash = table.Column<string>(type: "TEXT", maxLength: 1024, nullable: false),
                TokenType = table.Column<int>(type: "INTEGER", nullable: false),
                ExpiresAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                UsedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                RevokedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserTokens", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserTokens_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Cities",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                StateId = table.Column<long>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Acronym = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                IBGE = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cities", x => x.Id);
                table.ForeignKey(
                    name: "FK_Cities_States_StateId",
                    column: x => x.StateId,
                    principalTable: "States",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RestaurantMenuItems",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RestaurantMenuId = table.Column<long>(type: "INTEGER", nullable: false),
                CategoryId = table.Column<long>(type: "INTEGER", nullable: false),
                InventoryId = table.Column<long>(type: "INTEGER", nullable: true),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Price = table.Column<decimal>(type: "TEXT", nullable: false),
                PreparationTimeMinutes = table.Column<int>(type: "INTEGER", nullable: false),
                IsAvailable = table.Column<bool>(type: "INTEGER", nullable: false),
                NutritionalInformation = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                ShowOnMenuInitialPage = table.Column<bool>(type: "INTEGER", nullable: false),
                ActiveItem = table.Column<bool>(type: "INTEGER", nullable: false),
                Type = table.Column<int>(type: "INTEGER", nullable: false),
                CustomizationType = table.Column<int>(type: "INTEGER", nullable: true),
                Ingredients = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RestaurantMenuItems", x => x.Id);
                table.CheckConstraint("CK_RestaurantMenuItems_1", "CAST(Price AS REAL) >= 0");
                table.CheckConstraint("CK_RestaurantMenuItems_2", "PreparationTimeMinutes >= 0");
                table.ForeignKey(
                    name: "FK_RestaurantMenuItems_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RestaurantMenuItems_RestaurantInventory_InventoryId",
                    column: x => x.InventoryId,
                    principalTable: "RestaurantInventory",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RestaurantMenuItems_RestaurantMenus_RestaurantMenuId",
                    column: x => x.RestaurantMenuId,
                    principalTable: "RestaurantMenus",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Payments",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                OrderId = table.Column<long>(type: "INTEGER", nullable: false),
                PaymentProviderId = table.Column<long>(type: "INTEGER", nullable: false),
                AntiFraudAnalysisId = table.Column<long>(type: "INTEGER", nullable: true),
                PaymentReceiptId = table.Column<long>(type: "INTEGER", nullable: true),
                Value = table.Column<decimal>(type: "TEXT", nullable: false),
                PaymentDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                Status = table.Column<int>(type: "INTEGER", nullable: false),
                Observations = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Payments", x => x.Id);
                table.CheckConstraint("CK_Payments_Value", "CAST(Value AS REAL) >= 0");
                table.ForeignKey(
                    name: "FK_Payments_AntiFraudAnalyses_AntiFraudAnalysisId",
                    column: x => x.AntiFraudAnalysisId,
                    principalTable: "AntiFraudAnalyses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Payments_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Payments_PaymentProviders_PaymentProviderId",
                    column: x => x.PaymentProviderId,
                    principalTable: "PaymentProviders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Payments_PaymentReceipts_PaymentReceiptId",
                    column: x => x.PaymentReceiptId,
                    principalTable: "PaymentReceipts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Addresses",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                CityId = table.Column<long>(type: "INTEGER", nullable: false),
                Street = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                Number = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                AdditionalInfo = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                Neighborhood = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                PostalCode = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Latitude = table.Column<double>(type: "REAL", nullable: true),
                Longitude = table.Column<double>(type: "REAL", nullable: true),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Addresses", x => x.Id);
                table.ForeignKey(
                    name: "FK_Addresses_Cities_CityId",
                    column: x => x.CityId,
                    principalTable: "Cities",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "OrderItems",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                OrderId = table.Column<long>(type: "INTEGER", nullable: false),
                RestaurantMenuItemId = table.Column<long>(type: "INTEGER", nullable: false),
                Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                UnitPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                Subtotal = table.Column<decimal>(type: "TEXT", nullable: false),
                Observations = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderItems", x => x.Id);
                table.CheckConstraint("CK_OrderItems_1", "Quantity > 0");
                table.CheckConstraint("CK_OrderItems_2", "CAST(UnitPrice AS REAL) >= 0 AND CAST(Subtotal AS REAL) >= 0");
                table.ForeignKey(
                    name: "FK_OrderItems_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_OrderItems_RestaurantMenuItems_RestaurantMenuItemId",
                    column: x => x.RestaurantMenuItemId,
                    principalTable: "RestaurantMenuItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RecipeItems",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                MenuItemId = table.Column<long>(type: "INTEGER", nullable: false),
                IngredientItemId = table.Column<long>(type: "INTEGER", nullable: false),
                Quantity = table.Column<decimal>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecipeItems", x => x.Id);
                table.CheckConstraint("CK_RecipeItems_1", "CAST(Quantity AS REAL) > 0");
                table.CheckConstraint("CK_RecipeItems_2", "MenuItemId <> IngredientItemId");
                table.ForeignKey(
                    name: "FK_RecipeItems_RestaurantMenuItems_IngredientItemId",
                    column: x => x.IngredientItemId,
                    principalTable: "RestaurantMenuItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RecipeItems_RestaurantMenuItems_MenuItemId",
                    column: x => x.MenuItemId,
                    principalTable: "RestaurantMenuItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Deliveries",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                OrderId = table.Column<long>(type: "INTEGER", nullable: false),
                DeliveryBoyId = table.Column<long>(type: "INTEGER", nullable: true),
                FreightChargeId = table.Column<long>(type: "INTEGER", nullable: false),
                OriginAddressId = table.Column<long>(type: "INTEGER", nullable: false),
                DestinationAddressId = table.Column<long>(type: "INTEGER", nullable: false),
                FreightValue = table.Column<decimal>(type: "TEXT", nullable: false),
                DistanceKm = table.Column<decimal>(type: "TEXT", nullable: true),
                EstimatedDeliveryMinutes = table.Column<int>(type: "INTEGER", nullable: true),
                DeliveryDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeliveryStatus = table.Column<int>(type: "INTEGER", nullable: false),
                IsAuthorized = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                Observations = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Deliveries", x => x.Id);
                table.CheckConstraint("CK_Deliveries_Values", "CAST(FreightValue AS REAL) >= 0 AND (DistanceKm IS NULL OR CAST(DistanceKm AS REAL) >= 0) AND (EstimatedDeliveryMinutes IS NULL OR EstimatedDeliveryMinutes >= 0)");
                table.ForeignKey(
                    name: "FK_Deliveries_Addresses_DestinationAddressId",
                    column: x => x.DestinationAddressId,
                    principalTable: "Addresses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Deliveries_Addresses_OriginAddressId",
                    column: x => x.OriginAddressId,
                    principalTable: "Addresses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Deliveries_FreightCharges_FreightChargeId",
                    column: x => x.FreightChargeId,
                    principalTable: "FreightCharges",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Deliveries_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Deliveries_Users_DeliveryBoyId",
                    column: x => x.DeliveryBoyId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RestaurantAddresses",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RestaurantId = table.Column<long>(type: "INTEGER", nullable: false),
                AddressId = table.Column<long>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RestaurantAddresses", x => x.Id);
                table.ForeignKey(
                    name: "FK_RestaurantAddresses_Addresses_AddressId",
                    column: x => x.AddressId,
                    principalTable: "Addresses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RestaurantAddresses_Restaurants_RestaurantId",
                    column: x => x.RestaurantId,
                    principalTable: "Restaurants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "UserAddresses",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<long>(type: "INTEGER", nullable: false),
                AddressId = table.Column<long>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserAddresses", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserAddresses_Addresses_AddressId",
                    column: x => x.AddressId,
                    principalTable: "Addresses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_UserAddresses_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "OrderItemComponents",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                OrderItemId = table.Column<long>(type: "INTEGER", nullable: false),
                RestaurantMenuItemId = table.Column<long>(type: "INTEGER", nullable: false),
                Quantity = table.Column<decimal>(type: "TEXT", nullable: false),
                UnitPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                Subtotal = table.Column<decimal>(type: "TEXT", nullable: false),
                Observations = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderItemComponents", x => x.Id);
                table.CheckConstraint("CK_OrderItemComponents_1", "CAST(Quantity AS REAL) > 0");
                table.CheckConstraint("CK_OrderItemComponents_2", "CAST(UnitPrice AS REAL) >= 0 AND CAST(Subtotal AS REAL) >= 0");
                table.ForeignKey(
                    name: "FK_OrderItemComponents_OrderItems_OrderItemId",
                    column: x => x.OrderItemId,
                    principalTable: "OrderItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_OrderItemComponents_RestaurantMenuItems_RestaurantMenuItemId",
                    column: x => x.RestaurantMenuItemId,
                    principalTable: "RestaurantMenuItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Addresses_CityId",
            table: "Addresses",
            column: "CityId");

        migrationBuilder.CreateIndex(
            name: "IX_Cities_IBGE",
            table: "Cities",
            column: "IBGE",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Cities_StateId",
            table: "Cities",
            column: "StateId");

        migrationBuilder.CreateIndex(
            name: "IX_Countries_Acronym",
            table: "Countries",
            column: "Acronym",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Coupons_Code",
            table: "Coupons",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Deliveries_DeliveryBoyId",
            table: "Deliveries",
            column: "DeliveryBoyId");

        migrationBuilder.CreateIndex(
            name: "IX_Deliveries_DestinationAddressId",
            table: "Deliveries",
            column: "DestinationAddressId");

        migrationBuilder.CreateIndex(
            name: "IX_Deliveries_FreightChargeId",
            table: "Deliveries",
            column: "FreightChargeId");

        migrationBuilder.CreateIndex(
            name: "IX_Deliveries_OrderId",
            table: "Deliveries",
            column: "OrderId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Deliveries_OriginAddressId",
            table: "Deliveries",
            column: "OriginAddressId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderItemComponents_OrderItemId",
            table: "OrderItemComponents",
            column: "OrderItemId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderItemComponents_RestaurantMenuItemId",
            table: "OrderItemComponents",
            column: "RestaurantMenuItemId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderItems_OrderId",
            table: "OrderItems",
            column: "OrderId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderItems_RestaurantMenuItemId",
            table: "OrderItems",
            column: "RestaurantMenuItemId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_OrderStatusId",
            table: "Orders",
            column: "OrderStatusId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_OrderUniqueIdentifier",
            table: "Orders",
            column: "OrderUniqueIdentifier",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Orders_RestaurantId",
            table: "Orders",
            column: "RestaurantId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_SalesChannelId",
            table: "Orders",
            column: "SalesChannelId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_UserId",
            table: "Orders",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderStatuses_Name",
            table: "OrderStatuses",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PaymentProviders_Name",
            table: "PaymentProviders",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Payments_AntiFraudAnalysisId",
            table: "Payments",
            column: "AntiFraudAnalysisId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Payments_OrderId",
            table: "Payments",
            column: "OrderId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Payments_PaymentProviderId",
            table: "Payments",
            column: "PaymentProviderId");

        migrationBuilder.CreateIndex(
            name: "IX_Payments_PaymentReceiptId",
            table: "Payments",
            column: "PaymentReceiptId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PermissionRoles_PermissionId",
            table: "PermissionRoles",
            column: "PermissionId");

        migrationBuilder.CreateIndex(
            name: "IX_PermissionRoles_RoleId_PermissionId",
            table: "PermissionRoles",
            columns: new[] { "RoleId", "PermissionId" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Permissions_Code",
            table: "Permissions",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RecipeItems_IngredientItemId",
            table: "RecipeItems",
            column: "IngredientItemId");

        migrationBuilder.CreateIndex(
            name: "IX_RecipeItems_MenuItemId_IngredientItemId",
            table: "RecipeItems",
            columns: new[] { "MenuItemId", "IngredientItemId" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantAddresses_AddressId",
            table: "RestaurantAddresses",
            column: "AddressId");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantAddresses_RestaurantId_AddressId",
            table: "RestaurantAddresses",
            columns: new[] { "RestaurantId", "AddressId" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantCategories_CategoryId",
            table: "RestaurantCategories",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantCategories_RestaurantId_CategoryId",
            table: "RestaurantCategories",
            columns: new[] { "RestaurantId", "CategoryId" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantEmployees_RestaurantId_UserId",
            table: "RestaurantEmployees",
            columns: new[] { "RestaurantId", "UserId" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantEmployees_UserId",
            table: "RestaurantEmployees",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantInventory_RestaurantId",
            table: "RestaurantInventory",
            column: "RestaurantId");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantMenuItems_CategoryId",
            table: "RestaurantMenuItems",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantMenuItems_InventoryId",
            table: "RestaurantMenuItems",
            column: "InventoryId");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantMenuItems_RestaurantMenuId",
            table: "RestaurantMenuItems",
            column: "RestaurantMenuId");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantMenus_RestaurantId",
            table: "RestaurantMenus",
            column: "RestaurantId",
            unique: true,
            filter: "\"DeletedAt\" IS NULL AND \"MenuStatus\" = 1");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantOwners_RestaurantId_UserId",
            table: "RestaurantOwners",
            columns: new[] { "RestaurantId", "UserId" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantOwners_UserId",
            table: "RestaurantOwners",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantPhones_PhoneId",
            table: "RestaurantPhones",
            column: "PhoneId");

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantPhones_RestaurantId_PhoneId",
            table: "RestaurantPhones",
            columns: new[] { "RestaurantId", "PhoneId" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Roles_Name",
            table: "Roles",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SalesChannels_Name",
            table: "SalesChannels",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_States_CountryId_Acronym",
            table: "States",
            columns: new[] { "CountryId", "Acronym" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UserAddresses_AddressId",
            table: "UserAddresses",
            column: "AddressId");

        migrationBuilder.CreateIndex(
            name: "IX_UserAddresses_UserId_AddressId",
            table: "UserAddresses",
            columns: new[] { "UserId", "AddressId" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_UserConfigurations_UserId_Key",
            table: "UserConfigurations",
            columns: new[] { "UserId", "Key" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_UserPhones_PhoneId",
            table: "UserPhones",
            column: "PhoneId");

        migrationBuilder.CreateIndex(
            name: "IX_UserPhones_UserId_PhoneId",
            table: "UserPhones",
            columns: new[] { "UserId", "PhoneId" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_UserRoles_RoleId",
            table: "UserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "IX_UserRoles_UserId_RoleId",
            table: "UserRoles",
            columns: new[] { "UserId", "RoleId" },
            unique: true,
            filter: "\"DeletedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UserTokens_TokenHash",
            table: "UserTokens",
            column: "TokenHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UserTokens_UserId",
            table: "UserTokens",
            column: "UserId");

        // SQLite expression index limits active global configurations to one.
        migrationBuilder.Sql("CREATE UNIQUE INDEX IX_GlobalConfigurations_OneActive ON GlobalConfigurations ((1)) WHERE DeletedAt IS NULL;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Coupons");

        migrationBuilder.DropTable(
            name: "Deliveries");

        migrationBuilder.DropTable(
            name: "GlobalConfigurations");

        migrationBuilder.DropTable(
            name: "OrderItemComponents");

        migrationBuilder.DropTable(
            name: "Payments");

        migrationBuilder.DropTable(
            name: "PermissionRoles");

        migrationBuilder.DropTable(
            name: "RecipeItems");

        migrationBuilder.DropTable(
            name: "RestaurantAddresses");

        migrationBuilder.DropTable(
            name: "RestaurantCategories");

        migrationBuilder.DropTable(
            name: "RestaurantEmployees");

        migrationBuilder.DropTable(
            name: "RestaurantOwners");

        migrationBuilder.DropTable(
            name: "RestaurantPhones");

        migrationBuilder.DropTable(
            name: "UserAddresses");

        migrationBuilder.DropTable(
            name: "UserConfigurations");

        migrationBuilder.DropTable(
            name: "UserPhones");

        migrationBuilder.DropTable(
            name: "UserRoles");

        migrationBuilder.DropTable(
            name: "UserTokens");

        migrationBuilder.DropTable(
            name: "FreightCharges");

        migrationBuilder.DropTable(
            name: "OrderItems");

        migrationBuilder.DropTable(
            name: "AntiFraudAnalyses");

        migrationBuilder.DropTable(
            name: "PaymentProviders");

        migrationBuilder.DropTable(
            name: "PaymentReceipts");

        migrationBuilder.DropTable(
            name: "Permissions");

        migrationBuilder.DropTable(
            name: "Addresses");

        migrationBuilder.DropTable(
            name: "Phones");

        migrationBuilder.DropTable(
            name: "Roles");

        migrationBuilder.DropTable(
            name: "Orders");

        migrationBuilder.DropTable(
            name: "RestaurantMenuItems");

        migrationBuilder.DropTable(
            name: "Cities");

        migrationBuilder.DropTable(
            name: "OrderStatuses");

        migrationBuilder.DropTable(
            name: "SalesChannels");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "Categories");

        migrationBuilder.DropTable(
            name: "RestaurantInventory");

        migrationBuilder.DropTable(
            name: "RestaurantMenus");

        migrationBuilder.DropTable(
            name: "States");

        migrationBuilder.DropTable(
            name: "Restaurants");

        migrationBuilder.DropTable(
            name: "Countries");
    }
}
