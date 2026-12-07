using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace QuaiTrack.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddSortiTask : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SortiTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DockNumber = table.Column<int>(type: "integer", nullable: false),
                    TrailerNumber = table.Column<string>(type: "text", nullable: false),
                    Destination = table.Column<string>(type: "text", nullable: false),
                    Content = table.Column<string>(type: "text", nullable: true),
                    TemperatureType = table.Column<string>(type: "text", nullable: true),
                    IsCompleted = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletedByUserId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SortiTasks", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 255, DateTimeKind.Utc).AddTicks(4640));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 255, DateTimeKind.Utc).AddTicks(4650));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 255, DateTimeKind.Utc).AddTicks(4650));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1100));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1110));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1110));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1110));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1110));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1120));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 7,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1120));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 8,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1120));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 9,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1120));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 10,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1130));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 11,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1130));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 12,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1130));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 13,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1130));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 14,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1130));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 15,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1130));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 16,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1130));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 17,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1130));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 18,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1130));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 19,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1140));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 20,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1140));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 21,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1140));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 22,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1140));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 23,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1140));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 24,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1140));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 25,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1230));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 26,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1230));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 27,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 28,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 29,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 30,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 31,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1250));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 32,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1250));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 33,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1250));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 34,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1250));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 35,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1250));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 36,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1250));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 37,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1250));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 38,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 39,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 40,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 41,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 42,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 43,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 44,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 45,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 46,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 47,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 48,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 49,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1270));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 50,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 14, 33, 31, 256, DateTimeKind.Utc).AddTicks(1270));

            migrationBuilder.CreateIndex(
                name: "IX_SortiTasks_IsCompleted",
                table: "SortiTasks",
                column: "IsCompleted");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SortiTasks");

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 671, DateTimeKind.Utc).AddTicks(80));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 671, DateTimeKind.Utc).AddTicks(90));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 671, DateTimeKind.Utc).AddTicks(90));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(20));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(30));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(30));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(30));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(40));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(40));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 7,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(50));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 8,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(50));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 9,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(50));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 10,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(50));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 11,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(60));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 12,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(60));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 13,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(60));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 14,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(220));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 15,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(220));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 16,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(230));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 17,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(230));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 18,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(230));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 19,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 20,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 21,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 22,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 23,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 24,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(240));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 25,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(250));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 26,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(250));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 27,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(250));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 28,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 29,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 30,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 31,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(260));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 32,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(270));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 33,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(270));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 34,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(270));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 35,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(270));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 36,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 37,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 38,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 39,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 40,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 41,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 42,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(280));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 43,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 44,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 45,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 46,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 47,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 48,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(290));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 49,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(300));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 50,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 10, 13, 17, 5, 672, DateTimeKind.Utc).AddTicks(300));
        }
    }
}
