using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace QuaiTrack.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddDieselLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DieselLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Camion = table.Column<string>(type: "text", nullable: false),
                    Kilometrage = table.Column<int>(type: "integer", nullable: false),
                    Litres = table.Column<double>(type: "double precision", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    ShunterId = table.Column<string>(type: "text", nullable: false),
                    ShunterName = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DieselLogs", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 423, DateTimeKind.Utc).AddTicks(7770));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 423, DateTimeKind.Utc).AddTicks(7770));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 423, DateTimeKind.Utc).AddTicks(7780));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5340));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5350));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5350));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5350));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5350));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5360));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 7,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5360));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 8,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5360));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 9,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5380));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 10,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5380));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 11,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5380));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 12,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5380));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 13,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5380));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 14,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5380));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 15,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5390));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 16,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5390));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 17,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5390));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 18,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5390));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 19,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5390));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 20,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5390));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 21,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5390));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 22,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 23,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 24,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 25,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 26,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 27,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 28,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 29,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 30,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 31,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 32,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 33,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 34,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 35,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 36,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 37,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 38,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 39,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 40,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 41,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 42,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 43,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 44,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 45,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 46,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5420));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 47,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5430));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 48,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5430));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 49,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5430));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 50,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 13, 52, 27, 424, DateTimeKind.Utc).AddTicks(5430));

            migrationBuilder.CreateIndex(
                name: "IX_DieselLogs_Camion",
                table: "DieselLogs",
                column: "Camion");

            migrationBuilder.CreateIndex(
                name: "IX_DieselLogs_CreatedAt",
                table: "DieselLogs",
                column: "CreatedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DieselLogs");

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 698, DateTimeKind.Utc).AddTicks(430));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 698, DateTimeKind.Utc).AddTicks(440));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 698, DateTimeKind.Utc).AddTicks(440));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5160));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5170));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5170));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5180));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5180));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5180));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 7,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5190));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 8,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5190));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 9,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5190));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 10,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5200));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 11,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5200));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 12,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5200));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 13,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5200));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 14,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5200));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 15,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5200));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 16,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5210));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 17,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5210));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 18,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5210));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 19,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5220));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 20,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5220));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 21,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5220));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 22,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5220));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 23,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5220));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 24,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5220));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 25,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5230));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 26,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5230));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 27,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5230));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 28,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5230));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 29,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 30,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 31,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 32,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 33,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 34,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5270));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 35,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5270));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 36,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5270));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 37,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5270));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 38,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5270));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 39,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5270));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 40,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 41,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 42,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 43,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 44,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 45,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 46,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 47,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 48,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 49,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 50,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 11, 12, 54, 38, 699, DateTimeKind.Utc).AddTicks(5290));
        }
    }
}
