using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elysium.Intelligence.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditCorrelationAndEmailDelivery : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FailureReason",
                table: "NotificationAttempts",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdempotencyKey",
                table: "NotificationAttempts",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsTerminal",
                table: "NotificationAttempts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "TemplateKey",
                table: "NotificationAttempts",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CorrelationId",
                table: "AuditRecords",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotificationAttempts_IdempotencyKey",
                table: "NotificationAttempts",
                column: "IdempotencyKey",
                unique: true,
                filter: "[IdempotencyKey] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NotificationAttempts_IdempotencyKey",
                table: "NotificationAttempts");

            migrationBuilder.DropColumn(
                name: "FailureReason",
                table: "NotificationAttempts");

            migrationBuilder.DropColumn(
                name: "IdempotencyKey",
                table: "NotificationAttempts");

            migrationBuilder.DropColumn(
                name: "IsTerminal",
                table: "NotificationAttempts");

            migrationBuilder.DropColumn(
                name: "TemplateKey",
                table: "NotificationAttempts");

            migrationBuilder.DropColumn(
                name: "CorrelationId",
                table: "AuditRecords");
        }
    }
}
