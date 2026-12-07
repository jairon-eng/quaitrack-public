using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace QuaiTrack.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddRefreshTokens : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Token = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsRevoked = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_AppUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 686, DateTimeKind.Utc).AddTicks(4490));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 686, DateTimeKind.Utc).AddTicks(4500));

            migrationBuilder.UpdateData(
                table: "AppUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 686, DateTimeKind.Utc).AddTicks(4500));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9500));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9500));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9500));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9510));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9510));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9510));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 7,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9510));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 8,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9510));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 9,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9520));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 10,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9520));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 11,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9520));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 12,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9520));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 13,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9520));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 14,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9520));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 15,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9520));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 16,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9520));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 17,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9530));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 18,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9530));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 19,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9530));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 20,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9530));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 21,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9530));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 22,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9530));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 23,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9530));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 24,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9530));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 25,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9530));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 26,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9540));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 27,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9540));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 28,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9540));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 29,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9540));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 30,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9540));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 31,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9550));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 32,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9550));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 33,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9550));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 34,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9550));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 35,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9550));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 36,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9550));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 37,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9550));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 38,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9550));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 39,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9560));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 40,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9560));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 41,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9560));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 42,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9560));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 43,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9560));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 44,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9560));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 45,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9560));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 46,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9560));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 47,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9560));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 48,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9560));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 49,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9560));

            migrationBuilder.UpdateData(
                table: "Docks",
                keyColumn: "Id",
                keyValue: 50,
                column: "UpdatedAt",
                value: new DateTime(2026, 3, 17, 16, 46, 7, 687, DateTimeKind.Utc).AddTicks(9570));

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_Token",
                table: "RefreshTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RefreshTokens");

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
    }
}
