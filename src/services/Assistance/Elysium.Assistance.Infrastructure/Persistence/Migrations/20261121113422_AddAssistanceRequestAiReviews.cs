using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elysium.Assistance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAssistanceRequestAiReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssistanceRequestAiRecommendations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssistanceRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IntelligenceRecommendationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IntelligenceRowVersion = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    SubjectType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RecommendationKind = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProviderName = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ProviderVersion = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Confidence = table.Column<decimal>(type: "decimal(5,4)", precision: 5, scale: 4, nullable: false),
                    RecommendedPriority = table.Column<int>(type: "int", nullable: true),
                    Score = table.Column<decimal>(type: "decimal(5,4)", precision: 5, scale: 4, nullable: true),
                    Explanation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    GeneratedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReceivedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CorrelationId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssistanceRequestAiRecommendations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssistanceRequestAiRecommendations_AssistanceRequests_AssistanceRequestId",
                        column: x => x.AssistanceRequestId,
                        principalTable: "AssistanceRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssistanceRequestAiReviews",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssistanceRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AiRecommendationSnapshotId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IntelligenceRecommendationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReviewSequence = table.Column<int>(type: "int", nullable: false),
                    Decision = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OverrideReason = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ReviewNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ModifiedPriority = table.Column<int>(type: "int", nullable: true),
                    ModifiedCoordinatorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReviewerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReviewedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CorrelationId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssistanceRequestAiReviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssistanceRequestAiReviews_AssistanceRequestAiRecommendations_AiRecommendationSnapshotId",
                        column: x => x.AiRecommendationSnapshotId,
                        principalTable: "AssistanceRequestAiRecommendations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssistanceRequestAiReviews_AssistanceRequests_AssistanceRequestId",
                        column: x => x.AssistanceRequestId,
                        principalTable: "AssistanceRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequestAiRecommendations_AssistanceRequestId_ReceivedAtUtc",
                table: "AssistanceRequestAiRecommendations",
                columns: new[] { "AssistanceRequestId", "ReceivedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequestAiRecommendations_IntelligenceRecommendationId",
                table: "AssistanceRequestAiRecommendations",
                column: "IntelligenceRecommendationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequestAiReviews_AiRecommendationSnapshotId_ReviewSequence",
                table: "AssistanceRequestAiReviews",
                columns: new[] { "AiRecommendationSnapshotId", "ReviewSequence" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequestAiReviews_AssistanceRequestId_ReviewedAtUtc",
                table: "AssistanceRequestAiReviews",
                columns: new[] { "AssistanceRequestId", "ReviewedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_AssistanceRequestAiReviews_ReviewerUserId",
                table: "AssistanceRequestAiReviews",
                column: "ReviewerUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssistanceRequestAiReviews");

            migrationBuilder.DropTable(
                name: "AssistanceRequestAiRecommendations");
        }
    }
}
