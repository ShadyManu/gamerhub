using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePollsTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PollAnswers_Polls_PollId",
                schema: "app",
                table: "PollAnswers");

            migrationBuilder.DropIndex(
                name: "IX_PollAnswers_PollId",
                schema: "app",
                table: "PollAnswers");

            migrationBuilder.DropColumn(
                name: "PollId",
                schema: "app",
                table: "PollAnswers");

            migrationBuilder.AlterColumn<string>(
                name: "Question",
                schema: "app",
                table: "Polls",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_PollAnswers_PollOptionId",
                schema: "app",
                table: "PollAnswers",
                column: "PollOptionId");

            migrationBuilder.AddForeignKey(
                name: "FK_PollAnswers_PollOptions_PollOptionId",
                schema: "app",
                table: "PollAnswers",
                column: "PollOptionId",
                principalSchema: "app",
                principalTable: "PollOptions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PollAnswers_PollOptions_PollOptionId",
                schema: "app",
                table: "PollAnswers");

            migrationBuilder.DropIndex(
                name: "IX_PollAnswers_PollOptionId",
                schema: "app",
                table: "PollAnswers");

            migrationBuilder.AlterColumn<string>(
                name: "Question",
                schema: "app",
                table: "Polls",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<Guid>(
                name: "PollId",
                schema: "app",
                table: "PollAnswers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_PollAnswers_PollId",
                schema: "app",
                table: "PollAnswers",
                column: "PollId");

            migrationBuilder.AddForeignKey(
                name: "FK_PollAnswers_Polls_PollId",
                schema: "app",
                table: "PollAnswers",
                column: "PollId",
                principalSchema: "app",
                principalTable: "Polls",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
