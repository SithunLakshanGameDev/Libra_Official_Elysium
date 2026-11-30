using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elysium.Operations.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class VolunteerOpportunitySystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TaskAssignments_TaskId",
                schema: "operations",
                table: "TaskAssignments");

            migrationBuilder.AddColumn<int>(
                name: "Capacity",
                schema: "operations",
                table: "VolunteerTasks",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                schema: "operations",
                table: "VolunteerTasks",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CoordinatorUserId",
                schema: "operations",
                table: "VolunteerTasks",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CrisisId",
                schema: "operations",
                table: "VolunteerTasks",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HeldCount",
                schema: "operations",
                table: "VolunteerTasks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                schema: "operations",
                table: "VolunteerTasks",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationName",
                schema: "operations",
                table: "VolunteerTasks",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                schema: "operations",
                table: "VolunteerTasks",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrganisationId",
                schema: "operations",
                table: "VolunteerTasks",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Priority",
                schema: "operations",
                table: "VolunteerTasks",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PublishStatus",
                schema: "operations",
                table: "VolunteerTasks",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReportingInstructions",
                schema: "operations",
                table: "VolunteerTasks",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Source",
                schema: "operations",
                table: "VolunteerTasks",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AdditionalInfo",
                schema: "operations",
                table: "Volunteers",
                type: "nvarchar(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Area",
                schema: "operations",
                table: "Volunteers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "operations",
                table: "Volunteers",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyContactName",
                schema: "operations",
                table: "Volunteers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyContactPhone",
                schema: "operations",
                table: "Volunteers",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Experience",
                schema: "operations",
                table: "Volunteers",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreferredCategories",
                schema: "operations",
                table: "Volunteers",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReviewedByUserId",
                schema: "operations",
                table: "Volunteers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                schema: "operations",
                table: "TaskAssignments",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<Guid>(
                name: "AttendanceRecordedByUserId",
                schema: "operations",
                table: "TaskAssignments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CancelReason",
                schema: "operations",
                table: "TaskAssignments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CancelledAtUtc",
                schema: "operations",
                table: "TaskAssignments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CancelledByUserId",
                schema: "operations",
                table: "TaskAssignments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Feedback",
                schema: "operations",
                table: "TaskAssignments",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Reference",
                schema: "operations",
                table: "TaskAssignments",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "VolunteerTaskRequiredSkills",
                schema: "operations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VolunteerTaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VolunteerTaskRequiredSkills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VolunteerTaskRequiredSkills_Skills_SkillId",
                        column: x => x.SkillId,
                        principalSchema: "operations",
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VolunteerTaskRequiredSkills_VolunteerTasks_VolunteerTaskId",
                        column: x => x.VolunteerTaskId,
                        principalSchema: "operations",
                        principalTable: "VolunteerTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql("""
                UPDATE operations.TaskAssignments SET Reference = CONCAT('VA-', SUBSTRING(REPLACE(CAST(Id AS nvarchar(36)), '-', ''), 1, 8))
                WHERE Reference = '' OR Reference IS NULL;

                UPDATE operations.TaskAssignments SET Status = 'Confirmed' WHERE Status IN ('Assigned', 'Accepted');
                UPDATE operations.TaskAssignments SET Status = 'Rejected' WHERE Status = 'Declined';

                UPDATE operations.VolunteerTasks SET Priority = 'Normal' WHERE Priority = '' OR Priority IS NULL;
                UPDATE operations.VolunteerTasks SET PublishStatus = 'Draft' WHERE PublishStatus = '' OR PublishStatus IS NULL;
                UPDATE operations.VolunteerTasks SET Source = 'Coordinator' WHERE Source = '' OR Source IS NULL;

                UPDATE vt SET HeldCount = counts.Cnt
                FROM operations.VolunteerTasks vt
                INNER JOIN (
                    SELECT TaskId, COUNT(*) AS Cnt
                    FROM operations.TaskAssignments
                    WHERE Status IN ('PendingConfirmation', 'Confirmed', 'InfoRequested')
                    GROUP BY TaskId
                ) counts ON counts.TaskId = vt.Id;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_VolunteerTasks_Category",
                schema: "operations",
                table: "VolunteerTasks",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_VolunteerTasks_PublishStatus_StartUtc",
                schema: "operations",
                table: "VolunteerTasks",
                columns: new[] { "PublishStatus", "StartUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_TaskAssignments_Reference",
                schema: "operations",
                table: "TaskAssignments",
                column: "Reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaskAssignments_TaskId_VolunteerId",
                schema: "operations",
                table: "TaskAssignments",
                columns: new[] { "TaskId", "VolunteerId" },
                unique: true,
                filter: "[Status] IN ('PendingConfirmation','Confirmed','InfoRequested')");

            migrationBuilder.CreateIndex(
                name: "IX_VolunteerTaskRequiredSkills_SkillId",
                schema: "operations",
                table: "VolunteerTaskRequiredSkills",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_VolunteerTaskRequiredSkills_VolunteerTaskId_SkillId",
                schema: "operations",
                table: "VolunteerTaskRequiredSkills",
                columns: new[] { "VolunteerTaskId", "SkillId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VolunteerTaskRequiredSkills",
                schema: "operations");

            migrationBuilder.DropIndex(
                name: "IX_VolunteerTasks_Category",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropIndex(
                name: "IX_VolunteerTasks_PublishStatus_StartUtc",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropIndex(
                name: "IX_TaskAssignments_Reference",
                schema: "operations",
                table: "TaskAssignments");

            migrationBuilder.DropIndex(
                name: "IX_TaskAssignments_TaskId_VolunteerId",
                schema: "operations",
                table: "TaskAssignments");

            migrationBuilder.DropColumn(
                name: "Capacity",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropColumn(
                name: "Category",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropColumn(
                name: "CoordinatorUserId",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropColumn(
                name: "CrisisId",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropColumn(
                name: "HeldCount",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropColumn(
                name: "Latitude",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropColumn(
                name: "LocationName",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropColumn(
                name: "Longitude",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropColumn(
                name: "OrganisationId",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropColumn(
                name: "Priority",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropColumn(
                name: "PublishStatus",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropColumn(
                name: "ReportingInstructions",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropColumn(
                name: "Source",
                schema: "operations",
                table: "VolunteerTasks");

            migrationBuilder.DropColumn(
                name: "AdditionalInfo",
                schema: "operations",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "Area",
                schema: "operations",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "operations",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "EmergencyContactName",
                schema: "operations",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "EmergencyContactPhone",
                schema: "operations",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "Experience",
                schema: "operations",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "PreferredCategories",
                schema: "operations",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "ReviewedByUserId",
                schema: "operations",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "AttendanceRecordedByUserId",
                schema: "operations",
                table: "TaskAssignments");

            migrationBuilder.DropColumn(
                name: "CancelReason",
                schema: "operations",
                table: "TaskAssignments");

            migrationBuilder.DropColumn(
                name: "CancelledAtUtc",
                schema: "operations",
                table: "TaskAssignments");

            migrationBuilder.DropColumn(
                name: "CancelledByUserId",
                schema: "operations",
                table: "TaskAssignments");

            migrationBuilder.DropColumn(
                name: "Feedback",
                schema: "operations",
                table: "TaskAssignments");

            migrationBuilder.DropColumn(
                name: "Reference",
                schema: "operations",
                table: "TaskAssignments");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                schema: "operations",
                table: "TaskAssignments",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.CreateIndex(
                name: "IX_TaskAssignments_TaskId",
                schema: "operations",
                table: "TaskAssignments",
                column: "TaskId",
                unique: true,
                filter: "[Status] IN ('Assigned','Accepted','Completed')");
        }
    }
}
