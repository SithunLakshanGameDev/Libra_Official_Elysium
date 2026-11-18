using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elysium.Assistance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAssistanceRequestLifecycle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ClosedAtUtc",
                table: "AssistanceRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ClosedByUserId",
                table: "AssistanceRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClosureReason",
                table: "AssistanceRequests",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequests_ClosedAtUtc",
                table: "AssistanceRequests",
                column: "ClosedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequests_ClosedByUserId",
                table: "AssistanceRequests",
                column: "ClosedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AssistanceRequests_ClosedAtUtc",
                table: "AssistanceRequests");

            migrationBuilder.DropIndex(
                name: "IX_AssistanceRequests_ClosedByUserId",
                table: "AssistanceRequests");

            migrationBuilder.DropColumn(
                name: "ClosedAtUtc",
                table: "AssistanceRequests");

            migrationBuilder.DropColumn(
                name: "ClosedByUserId",
                table: "AssistanceRequests");

            migrationBuilder.DropColumn(
                name: "ClosureReason",
                table: "AssistanceRequests");
        }
    }
}
