using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elysium.Operations.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ShelterAdministratorScoping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccessibilityNotes",
                schema: "operations",
                table: "Shelters",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactEmail",
                schema: "operations",
                table: "Shelters",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPhone",
                schema: "operations",
                table: "Shelters",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                schema: "operations",
                table: "Shelters",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ShelterAdministratorAssignments",
                schema: "operations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShelterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RemovedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShelterAdministratorAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShelterAdministratorAssignments_Shelters_ShelterId",
                        column: x => x.ShelterId,
                        principalSchema: "operations",
                        principalTable: "Shelters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShelterAdministratorAssignments_ShelterId",
                schema: "operations",
                table: "ShelterAdministratorAssignments",
                column: "ShelterId");

            migrationBuilder.CreateIndex(
                name: "IX_ShelterAdministratorAssignments_ShelterId_UserId",
                schema: "operations",
                table: "ShelterAdministratorAssignments",
                columns: new[] { "ShelterId", "UserId" },
                unique: true,
                filter: "[RemovedAtUtc] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ShelterAdministratorAssignments_UserId",
                schema: "operations",
                table: "ShelterAdministratorAssignments",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShelterAdministratorAssignments",
                schema: "operations");

            migrationBuilder.DropColumn(
                name: "AccessibilityNotes",
                schema: "operations",
                table: "Shelters");

            migrationBuilder.DropColumn(
                name: "ContactEmail",
                schema: "operations",
                table: "Shelters");

            migrationBuilder.DropColumn(
                name: "ContactPhone",
                schema: "operations",
                table: "Shelters");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "operations",
                table: "Shelters");
        }
    }
}
