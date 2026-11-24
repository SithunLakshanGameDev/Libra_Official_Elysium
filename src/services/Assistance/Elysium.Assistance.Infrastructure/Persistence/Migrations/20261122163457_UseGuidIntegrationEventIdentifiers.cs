using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elysium.Assistance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UseGuidIntegrationEventIdentifiers : Migration
    {
        /// <inheritdoc />
        protected override void Up(
    MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SourceMessageId",
                table: "AssistanceRequestAiRecommendations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CorrelationIdGuid",
                table: "AssistanceRequestAiRecommendations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CorrelationIdGuid",
                table: "AssistanceRequestAiReviews",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.Sql(
                """
        UPDATE AssistanceRequestAiRecommendations
        SET SourceMessageId = NEWID()
        WHERE SourceMessageId IS NULL;
        """);

            migrationBuilder.Sql(
                """
        UPDATE AssistanceRequestAiRecommendations
        SET CorrelationIdGuid =
            TRY_CONVERT(uniqueidentifier, CorrelationId);
        """);

            migrationBuilder.Sql(
                """
        UPDATE AssistanceRequestAiReviews
        SET CorrelationIdGuid =
            TRY_CONVERT(uniqueidentifier, CorrelationId);
        """);

            migrationBuilder.Sql(
                """
        IF EXISTS
        (
            SELECT 1
            FROM AssistanceRequestAiRecommendations
            WHERE CorrelationIdGuid IS NULL
        )
        BEGIN
            THROW 50001,
                'One or more AI recommendation correlation IDs are not valid UUID values.',
                1;
        END;
        """);

            migrationBuilder.Sql(
                """
        IF EXISTS
        (
            SELECT 1
            FROM AssistanceRequestAiReviews
            WHERE CorrelationIdGuid IS NULL
        )
        BEGIN
            THROW 50002,
                'One or more AI review correlation IDs are not valid UUID values.',
                1;
        END;
        """);

            migrationBuilder.DropColumn(
                name: "CorrelationId",
                table: "AssistanceRequestAiRecommendations");

            migrationBuilder.DropColumn(
                name: "CorrelationId",
                table: "AssistanceRequestAiReviews");

            migrationBuilder.RenameColumn(
                name: "CorrelationIdGuid",
                table: "AssistanceRequestAiRecommendations",
                newName: "CorrelationId");

            migrationBuilder.RenameColumn(
                name: "CorrelationIdGuid",
                table: "AssistanceRequestAiReviews",
                newName: "CorrelationId");

            migrationBuilder.AlterColumn<Guid>(
                name: "SourceMessageId",
                table: "AssistanceRequestAiRecommendations",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CorrelationId",
                table: "AssistanceRequestAiRecommendations",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CorrelationId",
                table: "AssistanceRequestAiReviews",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name:
                    "IX_AssistanceRequestAiRecommendations_SourceMessageId",
                table:
                    "AssistanceRequestAiRecommendations",
                column:
                    "SourceMessageId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(
    MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name:
                    "IX_AssistanceRequestAiRecommendations_SourceMessageId",
                table:
                    "AssistanceRequestAiRecommendations");

            migrationBuilder.AddColumn<string>(
                name: "CorrelationIdText",
                table: "AssistanceRequestAiRecommendations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CorrelationIdText",
                table: "AssistanceRequestAiReviews",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.Sql(
                """
        UPDATE AssistanceRequestAiRecommendations
        SET CorrelationIdText =
            CONVERT(nvarchar(100), CorrelationId);
        """);

            migrationBuilder.Sql(
                """
        UPDATE AssistanceRequestAiReviews
        SET CorrelationIdText =
            CONVERT(nvarchar(100), CorrelationId);
        """);

            migrationBuilder.DropColumn(
                name: "CorrelationId",
                table: "AssistanceRequestAiRecommendations");

            migrationBuilder.DropColumn(
                name: "CorrelationId",
                table: "AssistanceRequestAiReviews");

            migrationBuilder.RenameColumn(
                name: "CorrelationIdText",
                table: "AssistanceRequestAiRecommendations",
                newName: "CorrelationId");

            migrationBuilder.RenameColumn(
                name: "CorrelationIdText",
                table: "AssistanceRequestAiReviews",
                newName: "CorrelationId");

            migrationBuilder.AlterColumn<string>(
                name: "CorrelationId",
                table: "AssistanceRequestAiRecommendations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CorrelationId",
                table: "AssistanceRequestAiReviews",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "SourceMessageId",
                table: "AssistanceRequestAiRecommendations");
        }
    }
}
