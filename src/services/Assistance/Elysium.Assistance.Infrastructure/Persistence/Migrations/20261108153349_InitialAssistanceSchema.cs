using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elysium.Assistance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialAssistanceSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Crises",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Crises", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OperationalAreas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CrisisId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    RadiusKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationalAreas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperationalAreas_Crises_CrisisId",
                        column: x => x.CrisisId,
                        principalTable: "Crises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AssistanceRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CrisisId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OperationalAreaId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RequesterUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    PeopleAffected = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AssignedCoordinatorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SubmittedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssistanceRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssistanceRequests_Crises_CrisisId",
                        column: x => x.CrisisId,
                        principalTable: "Crises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssistanceRequests_OperationalAreas_OperationalAreaId",
                        column: x => x.OperationalAreaId,
                        principalTable: "OperationalAreas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AssistanceRequestStatusHistory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssistanceRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ToStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ChangedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChangedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssistanceRequestStatusHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssistanceRequestStatusHistory_AssistanceRequests_AssistanceRequestId",
                        column: x => x.AssistanceRequestId,
                        principalTable: "AssistanceRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequests_AssignedCoordinatorUserId",
                table: "AssistanceRequests",
                column: "AssignedCoordinatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequests_CrisisId",
                table: "AssistanceRequests",
                column: "CrisisId");

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequests_OperationalAreaId",
                table: "AssistanceRequests",
                column: "OperationalAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequests_ReferenceNumber",
                table: "AssistanceRequests",
                column: "ReferenceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequests_RequesterUserId",
                table: "AssistanceRequests",
                column: "RequesterUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequests_Status",
                table: "AssistanceRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequests_Status_SubmittedAtUtc",
                table: "AssistanceRequests",
                columns: new[] { "Status", "SubmittedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequests_SubmittedAtUtc",
                table: "AssistanceRequests",
                column: "SubmittedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequestStatusHistory_AssistanceRequestId",
                table: "AssistanceRequestStatusHistory",
                column: "AssistanceRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequestStatusHistory_AssistanceRequestId_ChangedAtUtc",
                table: "AssistanceRequestStatusHistory",
                columns: new[] { "AssistanceRequestId", "ChangedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequestStatusHistory_ChangedAtUtc",
                table: "AssistanceRequestStatusHistory",
                column: "ChangedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Crises_CreatedAtUtc",
                table: "Crises",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Crises_StartedAtUtc",
                table: "Crises",
                column: "StartedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Crises_Status",
                table: "Crises",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_OperationalAreas_CrisisId",
                table: "OperationalAreas",
                column: "CrisisId");

            migrationBuilder.CreateIndex(
                name: "IX_OperationalAreas_CrisisId_Name",
                table: "OperationalAreas",
                columns: new[] { "CrisisId", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssistanceRequestStatusHistory");

            migrationBuilder.DropTable(
                name: "AssistanceRequests");

            migrationBuilder.DropTable(
                name: "OperationalAreas");

            migrationBuilder.DropTable(
                name: "Crises");
        }
    }
}
