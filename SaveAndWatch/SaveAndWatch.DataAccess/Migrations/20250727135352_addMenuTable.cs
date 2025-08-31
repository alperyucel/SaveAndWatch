using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SaveAndWatch.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class addMenuTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Menus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AreaName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ControllerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Menus", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "86868886-ffac-48f4-8692-7a351a761ef5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "3687e9af-4204-43fb-9a4c-3405e045eb13");

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "Id", "ActionName", "Active", "AreaName", "ControllerName", "CreatedTime", "Icon", "Title", "UpdatedTime" },
                values: new object[,]
                {
                    { 1, "Index", true, "admin", "Home", new DateTime(2025, 7, 27, 16, 53, 51, 823, DateTimeKind.Local).AddTicks(1678), "nav-icon fas fa-tachometer-alt", "Dashboard", new DateTime(2025, 7, 27, 16, 53, 51, 823, DateTimeKind.Local).AddTicks(1688) },
                    { 2, "Index", true, "admin", "Movie", new DateTime(2025, 7, 27, 16, 53, 51, 823, DateTimeKind.Local).AddTicks(1695), "nav-icon fas fa-th", "Movies", new DateTime(2025, 7, 27, 16, 53, 51, 823, DateTimeKind.Local).AddTicks(1695) },
                    { 3, "Index", true, "admin", "Category", new DateTime(2025, 7, 27, 16, 53, 51, 823, DateTimeKind.Local).AddTicks(1697), "nav-icon fas fa-th", "Categories", new DateTime(2025, 7, 27, 16, 53, 51, 823, DateTimeKind.Local).AddTicks(1697) },
                    { 4, "Index", true, "admin", "Menu", new DateTime(2025, 7, 27, 16, 53, 51, 823, DateTimeKind.Local).AddTicks(1698), "nav-icon fas fa-th", "Menu Management", new DateTime(2025, 7, 27, 16, 53, 51, 823, DateTimeKind.Local).AddTicks(1699) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Menus");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "d4cedee0-0efa-4c07-a290-f81146d10aef");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "7a74dd87-3f3e-4b74-bf94-1d632db2ff68");
        }
    }
}
