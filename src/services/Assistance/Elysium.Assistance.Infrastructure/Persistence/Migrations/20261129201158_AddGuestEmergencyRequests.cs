using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elysium.Assistance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGuestEmergencyRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "RequesterUserId",
                table: "AssistanceRequests",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "GuestContactEmail",
                table: "AssistanceRequests",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuestContactName",
                table: "AssistanceRequests",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuestContactPhone",
                table: "AssistanceRequests",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrackingCodeHash",
                table: "AssistanceRequests",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Urgency",
                table: "AssistanceRequests",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Medium");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GuestContactEmail",
                table: "AssistanceRequests");

            migrationBuilder.DropColumn(
                name: "GuestContactName",
                table: "AssistanceRequests");

            migrationBuilder.DropColumn(
                name: "GuestContactPhone",
                table: "AssistanceRequests");

            migrationBuilder.DropColumn(
                name: "TrackingCodeHash",
                table: "AssistanceRequests");

            migrationBuilder.DropColumn(
                name: "Urgency",
                table: "AssistanceRequests");

            migrationBuilder.AlterColumn<Guid>(
                name: "RequesterUserId",
                table: "AssistanceRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);
        }
    }
}
