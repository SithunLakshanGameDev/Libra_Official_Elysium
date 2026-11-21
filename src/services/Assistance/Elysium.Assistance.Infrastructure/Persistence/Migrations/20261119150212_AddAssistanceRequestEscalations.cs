using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elysium.Assistance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAssistanceRequestEscalations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssistanceRequestEscalations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssistanceRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    EscalatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EscalatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResolvedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ResolvedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Resolution = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssistanceRequestEscalations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssistanceRequestEscalations_AssistanceRequests_AssistanceRequestId",
                        column: x => x.AssistanceRequestId,
                        principalTable: "AssistanceRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequestEscalations_AssistanceRequestId_EscalatedAtUtc",
                table: "AssistanceRequestEscalations",
                columns: new[] { "AssistanceRequestId", "EscalatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequestEscalations_EscalatedByUserId",
                table: "AssistanceRequestEscalations",
                column: "EscalatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequestEscalations_ResolvedByUserId",
                table: "AssistanceRequestEscalations",
                column: "ResolvedByUserId");

            migrationBuilder.CreateIndex(
                name: "UX_AssistanceRequestEscalations_OpenRequest",
                table: "AssistanceRequestEscalations",
                column: "AssistanceRequestId",
                unique: true,
                filter: "[ResolvedAtUtc] IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssistanceRequestEscalations");
        }
    }
}
