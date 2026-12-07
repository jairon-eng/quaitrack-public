using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuaiTrack.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ActivityLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    UserName = table.Column<string>(type: "text", nullable: false),
                    Action = table.Column<string>(type: "text", nullable: false),
                    Details = table.Column<string>(type: "text", nullable: true),
                    DockNumber = table.Column<int>(type: "integer", nullable: true),
                    TrailerNumber = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Alerts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TrailerNumber = table.Column<string>(type: "text", nullable: false),
                    DockNumber = table.Column<int>(type: "integer", nullable: true),
                    Message = table.Column<string>(type: "text", nullable: false),
                    SentByUserId = table.Column<string>(type: "text", nullable: false),
                    TargetUserId = table.Column<string>(type: "text", nullable: true),
                    IsConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    ConfirmedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ConfirmedByUserId = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alerts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PatioEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TrailerNumber = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    Content = table.Column<string>(type: "text", nullable: true),
                    TemperatureType = table.Column<string>(type: "text", nullable: true),
                    NeedsDiesel = table.Column<bool>(type: "boolean", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    Turno = table.Column<string>(type: "text", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatioEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Trailers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TrailerNumber = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    Content = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    NeedsDiesel = table.Column<bool>(type: "boolean", nullable: false),
                    LastDieselAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastDieselByUserId = table.Column<string>(type: "text", nullable: true),
                    IsInPatio = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trailers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Docks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DockNumber = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    IsSpecial = table.Column<bool>(type: "boolean", nullable: false),
                    SpecialLabel = table.Column<string>(type: "text", nullable: true),
                    TrailerId = table.Column<int>(type: "integer", nullable: true),
                    TemperatureType = table.Column<string>(type: "text", nullable: true),
                    CustomTemperature = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    UnloadingStartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedByUserId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Docks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Docks_Trailers_TrailerId",
                        column: x => x.TrailerId,
                        principalTable: "Trailers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "GarageEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TrailerId = table.Column<int>(type: "integer", nullable: false),
                    Problem = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    TicketNumber = table.Column<string>(type: "text", nullable: true),
                    EnteredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RepairedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedByUserId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GarageEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GarageEntries_Trailers_TrailerId",
                        column: x => x.TrailerId,
                        principalTable: "Trailers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Docks",
                columns: new[] { "Id", "CustomTemperature", "DockNumber", "IsSpecial", "Notes", "SpecialLabel", "Status", "TemperatureType", "TrailerId", "UnloadingStartedAt", "UpdatedAt", "UpdatedByUserId" },
                values: new object[,]
                {
                    { 1, null, 1, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4390), null },
                    { 2, null, 2, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4400), null },
                    { 3, null, 3, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4410), null },
                    { 4, null, 4, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4410), null },
                    { 5, null, 5, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4410), null },
                    { 6, null, 6, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4420), null },
                    { 7, null, 7, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4420), null },
                    { 8, null, 8, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4420), null },
                    { 9, null, 9, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4420), null },
                    { 10, null, 10, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4420), null },
                    { 11, null, 11, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4430), null },
                    { 12, null, 12, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4430), null },
                    { 13, null, 13, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4430), null },
                    { 14, null, 14, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4430), null },
                    { 15, null, 15, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4430), null },
                    { 16, null, 16, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4430), null },
                    { 17, null, 17, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4430), null },
                    { 18, null, 18, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4590), null },
                    { 19, null, 19, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4590), null },
                    { 20, null, 20, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4590), null },
                    { 21, null, 21, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4590), null },
                    { 22, null, 22, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4590), null },
                    { 23, null, 23, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4590), null },
                    { 24, null, 24, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4590), null },
                    { 25, null, 25, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4600), null },
                    { 26, null, 26, true, null, "POUBELLES", "Special", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4600), null },
                    { 27, null, 27, true, null, "ENTREPÔT CONGELÉ", "Special", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4600), null },
                    { 28, null, 28, true, null, "ENTREPÔT SEC", "Special", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4610), null },
                    { 29, null, 29, true, null, "ENTREPÔT FRAIS", "Special", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4610), null },
                    { 30, null, 30, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4610), null },
                    { 31, null, 31, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4610), null },
                    { 32, null, 32, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4610), null },
                    { 33, null, 33, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4610), null },
                    { 34, null, 34, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4620), null },
                    { 35, null, 35, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4620), null },
                    { 36, null, 36, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4620), null },
                    { 37, null, 37, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4620), null },
                    { 38, null, 38, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4630), null },
                    { 39, null, 39, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4630), null },
                    { 40, null, 40, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4630), null },
                    { 41, null, 41, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4630), null },
                    { 42, null, 42, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4630), null },
                    { 43, null, 43, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4630), null },
                    { 44, null, 44, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4640), null },
                    { 45, null, 45, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4640), null },
                    { 46, null, 46, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4640), null },
                    { 47, null, 47, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4640), null },
                    { 48, null, 48, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4640), null },
                    { 49, null, 49, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4640), null },
                    { 50, null, 50, false, null, null, "Libre", null, null, null, new DateTime(2026, 3, 9, 14, 1, 58, 40, DateTimeKind.Utc).AddTicks(4640), null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Docks_DockNumber",
                table: "Docks",
                column: "DockNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Docks_TrailerId",
                table: "Docks",
                column: "TrailerId");

            migrationBuilder.CreateIndex(
                name: "IX_GarageEntries_TrailerId",
                table: "GarageEntries",
                column: "TrailerId");

            migrationBuilder.CreateIndex(
                name: "IX_Trailers_TrailerNumber",
                table: "Trailers",
                column: "TrailerNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivityLogs");

            migrationBuilder.DropTable(
                name: "Alerts");

            migrationBuilder.DropTable(
                name: "Docks");

            migrationBuilder.DropTable(
                name: "GarageEntries");

            migrationBuilder.DropTable(
                name: "PatioEntries");

            migrationBuilder.DropTable(
                name: "Trailers");
        }
    }
}
