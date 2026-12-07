using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuaiTrack.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAppUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserName = table.Column<string>(type: "text", nullable: false),
                    FullName = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false),
                    PreferredLanguage = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppUsers", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "AppUsers",
                columns: new[] { "Id", "CreatedAt", "FullName", "IsActive", "PasswordHash", "PreferredLanguage", "Role", "UserName" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 10, 13, 17, 5, 671, DateTimeKind.Utc).AddTicks(80), "Marie Tremblay", true, "AQAAAAEAACcQAAAAEDummyHashForNow", "fr", "Coordinateur", "coord1" },
                    { 2, new DateTime(2026, 3, 10, 13, 17, 5, 671, DateTimeKind.Utc).AddTicks(90), "Alex Martin", true, "AQAAAAEAACcQAAAAEDummyHashForNow", "es", "Shunter", "alex" },
                    { 3, new DateTime(2026, 3, 10, 13, 17, 5, 671, DateTimeKind.Utc).AddTicks(90), "Admin QuaiTrack", true, "AQAAAAEAACcQAAAAEDummyHashForNow", "fr", "Admin", "admin" }
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_UserName",
                table: "AppUsers",
                column: "UserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppUsers");

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7250));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7250));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7350));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7350));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7350));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7360));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 7,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7360));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 8,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7360));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 9,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7360));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 10,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7360));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 11,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7360));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 12,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7360));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 13,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7370));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 14,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7370));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 15,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7370));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 16,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7370));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 17,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7370));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 18,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7370));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 19,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7370));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 20,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7380));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 21,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7380));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 22,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7380));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 23,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7380));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 24,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7380));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 25,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7380));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 26,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7380));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 27,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7380));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 28,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7390));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 29,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7390));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 30,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7390));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 31,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7390));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 32,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7390));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 33,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7390));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 34,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 35,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 36,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 37,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 38,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 39,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 40,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 41,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 42,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7400));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 43,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 44,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 45,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 46,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 47,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 48,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 49,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7410));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 50,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 9, 16, 7, 36, 253, DateTimeKind.Utc).AddTicks(7410));
        }
    }
}
