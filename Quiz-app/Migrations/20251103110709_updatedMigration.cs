using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Quiz_app.Migrations
{
    /// <inheritdoc />
    public partial class updatedMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Options_Options_OptionId",
                table: "Options");

            migrationBuilder.DropIndex(
                name: "IX_Options_OptionId",
                table: "Options");

            migrationBuilder.DropColumn(
                name: "OptionId",
                table: "Options");

            migrationBuilder.RenameColumn(
                name: "CorrectOption",
                table: "Options",
                newName: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_Options_QuestionId",
                table: "Options",
                column: "QuestionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Options_Questions_QuestionId",
                table: "Options",
                column: "QuestionId",
                principalTable: "Questions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Options_Questions_QuestionId",
                table: "Options");

            migrationBuilder.DropIndex(
                name: "IX_Options_QuestionId",
                table: "Options");

            migrationBuilder.RenameColumn(
                name: "QuestionId",
                table: "Options",
                newName: "CorrectOption");

            migrationBuilder.AddColumn<Guid>(
                name: "OptionId",
                table: "Options",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Options_OptionId",
                table: "Options",
                column: "OptionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Options_Options_OptionId",
                table: "Options",
                column: "OptionId",
                principalTable: "Options",
                principalColumn: "Id");
        }
    }
}
