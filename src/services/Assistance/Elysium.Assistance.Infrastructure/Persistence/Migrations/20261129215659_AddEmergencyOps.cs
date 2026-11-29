using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elysium.Assistance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEmergencyOps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "OperationalAreas",
                newName: "Title");

            migrationBuilder.RenameIndex(
                name: "IX_OperationalAreas_CrisisId_Name",
                table: "OperationalAreas",
                newName: "IX_OperationalAreas_CrisisId_Title");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "OperationalAreas",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "IsPublic",
                table: "OperationalAreas",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RadiusMetres",
                table: "OperationalAreas",
                type: "int",
                nullable: false,
                defaultValue: 1000);

            migrationBuilder.Sql(
                """
                UPDATE OperationalAreas
                SET RadiusMetres = CASE
                    WHEN RadiusKm <= 0 THEN 1000
                    ELSE CAST(ROUND(RadiusKm * 1000, 0) AS int)
                END;
                """);

            migrationBuilder.DropColumn(
                name: "RadiusKm",
                table: "OperationalAreas");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "OperationalAreas",
                type: "rowversion",
                rowVersion: true,
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "Severity",
                table: "OperationalAreas",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Medium");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "OperationalAreas",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Active");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "OperationalAreas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.Sql(
                """
                UPDATE OperationalAreas
                SET UpdatedAtUtc = CreatedAtUtc
                WHERE UpdatedAtUtc < '2000-01-01';
                """);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Crises",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Other");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Crises",
                type: "rowversion",
                rowVersion: true,
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "Severity",
                table: "Crises",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "High");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "Crises",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.Sql(
                """
                UPDATE Crises
                SET UpdatedAtUtc = CreatedAtUtc
                WHERE UpdatedAtUtc < '2000-01-01';

                UPDATE Crises SET Status = 'Monitoring' WHERE Status = 'Draft';
                UPDATE Crises SET Status = 'Resolved' WHERE Status = 'Closed';
                UPDATE Crises SET Status = 'Archived' WHERE Status = 'Cancelled';
                """);

            migrationBuilder.CreateTable(
                name: "Alerts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CrisisId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", maxLength: 8000, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AffectedAreaIdsJson = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    LocationText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IssuingAuthority = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PublishedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alerts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Alerts_Crises_CrisisId",
                        column: x => x.CrisisId,
                        principalTable: "Crises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CrisisStatusHistory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CrisisId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ToStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ChangedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChangedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CrisisStatusHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CrisisStatusHistory_Crises_CrisisId",
                        column: x => x.CrisisId,
                        principalTable: "Crises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AlertRevisions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AlertId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChangedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChangedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChangeSummary = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SnapshotJson = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlertRevisions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AlertRevisions_Alerts_AlertId",
                        column: x => x.AlertId,
                        principalTable: "Alerts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OperationalAreas_Status_IsPublic",
                table: "OperationalAreas",
                columns: new[] { "Status", "IsPublic" });

            migrationBuilder.CreateIndex(
                name: "IX_AlertRevisions_AlertId",
                table: "AlertRevisions",
                column: "AlertId");

            migrationBuilder.CreateIndex(
                name: "IX_AlertRevisions_ChangedAtUtc",
                table: "AlertRevisions",
                column: "ChangedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_CrisisId",
                table: "Alerts",
                column: "CrisisId");

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_ExpiresAtUtc",
                table: "Alerts",
                column: "ExpiresAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_PublishedAtUtc",
                table: "Alerts",
                column: "PublishedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_Status",
                table: "Alerts",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_CrisisStatusHistory_ChangedAtUtc",
                table: "CrisisStatusHistory",
                column: "ChangedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_CrisisStatusHistory_CrisisId",
                table: "CrisisStatusHistory",
                column: "CrisisId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlertRevisions");

            migrationBuilder.DropTable(
                name: "CrisisStatusHistory");

            migrationBuilder.DropTable(
                name: "Alerts");

            migrationBuilder.DropIndex(
                name: "IX_OperationalAreas_Status_IsPublic",
                table: "OperationalAreas");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "OperationalAreas");

            migrationBuilder.DropColumn(
                name: "IsPublic",
                table: "OperationalAreas");

            migrationBuilder.DropColumn(
                name: "RadiusMetres",
                table: "OperationalAreas");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "OperationalAreas");

            migrationBuilder.DropColumn(
                name: "Severity",
                table: "OperationalAreas");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "OperationalAreas");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "OperationalAreas");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Crises");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Crises");

            migrationBuilder.DropColumn(
                name: "Severity",
                table: "Crises");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "Crises");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "OperationalAreas",
                newName: "Name");

            migrationBuilder.RenameIndex(
                name: "IX_OperationalAreas_CrisisId_Title",
                table: "OperationalAreas",
                newName: "IX_OperationalAreas_CrisisId_Name");

            migrationBuilder.AddColumn<decimal>(
                name: "RadiusKm",
                table: "OperationalAreas",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }
    }
}
