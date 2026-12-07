using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuaiTrack.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddArchivedToPatioEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ArchivedAt",
                table: "PatioEntries",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "PatioEntries",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 388, DateTimeKind.Utc).AddTicks(2700));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 388, DateTimeKind.Utc).AddTicks(2700));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 388, DateTimeKind.Utc).AddTicks(2700));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6880));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6880));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6890));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6890));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6890));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6890));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 7,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6890));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 8,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6890));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 9,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6890));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 10,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6900));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 11,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6900));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 12,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6900));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 13,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6900));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 14,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6900));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 15,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6900));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 16,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6900));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 17,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6900));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 18,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 19,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 20,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 21,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 22,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 23,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 24,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 25,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 26,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 27,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 28,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6920));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 29,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6920));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 30,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6920));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 31,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6920));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 32,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6920));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 33,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6920));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 34,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6950));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 35,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6950));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 36,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6950));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 37,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6950));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 38,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6950));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 39,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6950));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 40,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6950));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 41,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6950));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 42,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6950));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 43,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6960));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 44,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6960));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 45,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6960));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 46,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6960));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 47,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6960));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 48,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6960));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 49,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6960));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 50,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 12, 45, 48, 389, DateTimeKind.Utc).AddTicks(6960));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArchivedAt",
                table: "PatioEntries");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "PatioEntries");

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 520, DateTimeKind.Utc).AddTicks(2020));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 520, DateTimeKind.Utc).AddTicks(2030));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 520, DateTimeKind.Utc).AddTicks(2050));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 7,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 8,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 9,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 10,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6440));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 11,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6440));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 12,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6440));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 13,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6440));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 14,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6440));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 15,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 16,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 17,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 18,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 19,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 20,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 21,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 22,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 23,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6450));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 24,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6460));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 25,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6460));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 26,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6460));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 27,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6460));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 28,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6460));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 29,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6460));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 30,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6470));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 31,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6470));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 32,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6470));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 33,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6470));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 34,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6470));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 35,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6470));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 36,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6470));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 37,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 38,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 39,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 40,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 41,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 42,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 43,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 44,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 45,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 46,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 47,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 48,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6490));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 49,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6490));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 50,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 16, 2, 33, 56, 521, DateTimeKind.Utc).AddTicks(6490));
        }
    }
}
