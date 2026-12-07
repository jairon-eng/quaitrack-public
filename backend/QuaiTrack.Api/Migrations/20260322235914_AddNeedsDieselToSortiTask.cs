using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuaiTrack.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddNeedsDieselToSortiTask : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "NeedsDiesel",
                table: "SortiTasks",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 885, DateTimeKind.Utc).AddTicks(2670));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 885, DateTimeKind.Utc).AddTicks(2680));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 885, DateTimeKind.Utc).AddTicks(2680));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1580));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1590));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1590));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1590));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1600));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1600));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 7,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1610));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 8,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1610));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 9,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1610));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 10,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1610));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 11,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1620));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 12,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1620));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 13,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1810));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 14,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1810));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 15,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1810));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 16,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1810));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 17,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1820));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 18,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1820));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 19,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1830));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 20,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1830));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 21,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1830));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 22,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1830));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 23,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1830));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 24,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1830));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 25,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1830));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 26,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1840));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 27,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1840));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 28,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1840));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 29,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1850));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 30,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1850));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 31,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1850));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 32,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1850));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 33,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1850));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 34,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1860));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 35,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1860));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 36,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1860));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 37,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1860));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 38,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1870));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 39,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1870));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 40,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1870));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 41,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1870));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 42,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1870));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 43,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1870));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 44,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1880));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 45,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1880));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 46,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1880));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 47,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1880));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 48,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1880));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 49,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1880));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 50,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 23, 59, 11, 887, DateTimeKind.Utc).AddTicks(1890));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NeedsDiesel",
                table: "SortiTasks");

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 561, DateTimeKind.Utc).AddTicks(8730));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 561, DateTimeKind.Utc).AddTicks(8730));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 561, DateTimeKind.Utc).AddTicks(8740));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3270));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3270));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 7,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 8,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 9,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 10,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 11,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 12,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 13,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 14,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 15,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 16,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3300));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 17,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3300));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 18,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3300));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 19,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3300));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 20,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3300));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 21,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3300));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 22,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3300));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 23,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3300));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 24,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3310));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 25,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3310));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 26,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3310));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 27,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3310));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 28,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3310));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 29,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3310));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 30,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3320));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 31,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3320));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 32,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3320));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 33,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3320));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 34,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3320));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 35,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3320));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 36,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3320));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 37,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3330));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 38,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3440));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 39,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 40,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 41,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 42,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 43,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 44,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 45,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 46,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 47,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 48,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3460));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 49,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3460));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 50,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 22, 14, 11, 57, 563, DateTimeKind.Utc).AddTicks(3460));
        }
    }
}
