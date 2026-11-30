using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elysium.Identity.Infrastructure.Persistence.Migrations;

public partial class AddRegistrationInvitationsAndOrgApplications : Migration
{
    // Companion Designer attributes register this migration with EF.
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Status",
            table: "Organisations",
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: false,
            defaultValue: "Approved");

        migrationBuilder.AddColumn<string>(
            name: "RequestedByUserId",
            table: "Organisations",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ContactEmail",
            table: "Organisations",
            type: "nvarchar(256)",
            maxLength: 256,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Description",
            table: "Organisations",
            type: "nvarchar(2000)",
            maxLength: 2000,
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "ReviewedAtUtc",
            table: "Organisations",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ReviewReason",
            table: "Organisations",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ReviewedByUserId",
            table: "Organisations",
            type: "nvarchar(128)",
            maxLength: 128,
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Organisations_Status",
            table: "Organisations",
            column: "Status");

        migrationBuilder.CreateTable(
            name: "StaffInvitations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                RoleName = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                TokenHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                InvitedByUserId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                CreatedUserId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ExpiresAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                AcceptedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                RevokedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StaffInvitations", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_StaffInvitations_NormalizedEmail",
            table: "StaffInvitations",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "IX_StaffInvitations_TokenHash",
            table: "StaffInvitations",
            column: "TokenHash",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "StaffInvitations");

        migrationBuilder.DropIndex(
            name: "IX_Organisations_Status",
            table: "Organisations");

        migrationBuilder.DropColumn(name: "Status", table: "Organisations");
        migrationBuilder.DropColumn(name: "RequestedByUserId", table: "Organisations");
        migrationBuilder.DropColumn(name: "ContactEmail", table: "Organisations");
        migrationBuilder.DropColumn(name: "Description", table: "Organisations");
        migrationBuilder.DropColumn(name: "ReviewedAtUtc", table: "Organisations");
        migrationBuilder.DropColumn(name: "ReviewReason", table: "Organisations");
        migrationBuilder.DropColumn(name: "ReviewedByUserId", table: "Organisations");
    }
}
