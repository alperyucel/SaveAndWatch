using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SaveAndWatch.DataAccess.Migrations.SaveAndWatchLOGDb
{
    /// <inheritdoc />
    public partial class addLogTypeData2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 27, 47, 243, DateTimeKind.Local).AddTicks(8818), new DateTime(2025, 7, 10, 3, 27, 47, 243, DateTimeKind.Local).AddTicks(8818) });

            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 27, 47, 243, DateTimeKind.Local).AddTicks(8820), new DateTime(2025, 7, 10, 3, 27, 47, 243, DateTimeKind.Local).AddTicks(8821) });

            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 27, 47, 243, DateTimeKind.Local).AddTicks(8823), new DateTime(2025, 7, 10, 3, 27, 47, 243, DateTimeKind.Local).AddTicks(8823) });

            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 27, 47, 243, DateTimeKind.Local).AddTicks(8825), new DateTime(2025, 7, 10, 3, 27, 47, 243, DateTimeKind.Local).AddTicks(8825) });

            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 27, 47, 243, DateTimeKind.Local).AddTicks(8827), new DateTime(2025, 7, 10, 3, 27, 47, 243, DateTimeKind.Local).AddTicks(8827) });

            migrationBuilder.InsertData(
                table: "LogTypes",
                columns: new[] { "Id", "Active", "CreatedTime", "LogTypeName", "UpdatedTime" },
                values: new object[,]
                {
                    { 6, true, new DateTime(2025, 7, 10, 3, 27, 47, 243, DateTimeKind.Local).AddTicks(8829), "Non Validation", new DateTime(2025, 7, 10, 3, 27, 47, 243, DateTimeKind.Local).AddTicks(8829) },
                    { 7, true, new DateTime(2025, 7, 10, 3, 27, 47, 243, DateTimeKind.Local).AddTicks(8830), "Not Found", new DateTime(2025, 7, 10, 3, 27, 47, 243, DateTimeKind.Local).AddTicks(8831) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 19, 16, 368, DateTimeKind.Local).AddTicks(4071), new DateTime(2025, 7, 10, 3, 19, 16, 368, DateTimeKind.Local).AddTicks(4071) });

            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 19, 16, 368, DateTimeKind.Local).AddTicks(4073), new DateTime(2025, 7, 10, 3, 19, 16, 368, DateTimeKind.Local).AddTicks(4074) });

            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 19, 16, 368, DateTimeKind.Local).AddTicks(4075), new DateTime(2025, 7, 10, 3, 19, 16, 368, DateTimeKind.Local).AddTicks(4076) });

            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 19, 16, 368, DateTimeKind.Local).AddTicks(4077), new DateTime(2025, 7, 10, 3, 19, 16, 368, DateTimeKind.Local).AddTicks(4078) });

            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 19, 16, 368, DateTimeKind.Local).AddTicks(4079), new DateTime(2025, 7, 10, 3, 19, 16, 368, DateTimeKind.Local).AddTicks(4080) });
        }
    }
}
