using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaveAndWatch.DataAccess.Migrations.SaveAndWatchLOGDb
{
    /// <inheritdoc />
    public partial class addDateTimeDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 16, 10, 817, DateTimeKind.Local).AddTicks(7147), new DateTime(2025, 7, 10, 3, 16, 10, 817, DateTimeKind.Local).AddTicks(7147) });

            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 16, 10, 817, DateTimeKind.Local).AddTicks(7150), new DateTime(2025, 7, 10, 3, 16, 10, 817, DateTimeKind.Local).AddTicks(7151) });

            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 16, 10, 817, DateTimeKind.Local).AddTicks(7153), new DateTime(2025, 7, 10, 3, 16, 10, 817, DateTimeKind.Local).AddTicks(7153) });

            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 16, 10, 817, DateTimeKind.Local).AddTicks(7154), new DateTime(2025, 7, 10, 3, 16, 10, 817, DateTimeKind.Local).AddTicks(7155) });

            migrationBuilder.UpdateData(
                table: "LogTypes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedTime", "UpdatedTime" },
                values: new object[] { new DateTime(2025, 7, 10, 3, 16, 10, 817, DateTimeKind.Local).AddTicks(7156), new DateTime(2025, 7, 10, 3, 16, 10, 817, DateTimeKind.Local).AddTicks(7157) });
        }
    }
}
