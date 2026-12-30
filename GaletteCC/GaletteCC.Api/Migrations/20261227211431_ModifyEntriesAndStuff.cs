using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GaletteCC.Api.Migrations
{
    /// <inheritdoc />
    public partial class ModifyEntriesAndStuff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Journals_Users_UserId",
                table: "Journals");

            migrationBuilder.DropIndex(
                name: "IX_Journals_UserId",
                table: "Journals");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Journals");

            migrationBuilder.AddColumn<Guid>(
                name: "JournalId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "CarboHydrates",
                table: "Entries",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Fats",
                table: "Entries",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Protein",
                table: "Entries",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalCarboHydrates",
                table: "DailyEntries",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalFats",
                table: "DailyEntries",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalProtein",
                table: "DailyEntries",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_JournalId",
                table: "Users",
                column: "JournalId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Journals_JournalId",
                table: "Users",
                column: "JournalId",
                principalTable: "Journals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Journals_JournalId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_JournalId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "JournalId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CarboHydrates",
                table: "Entries");

            migrationBuilder.DropColumn(
                name: "Fats",
                table: "Entries");

            migrationBuilder.DropColumn(
                name: "Protein",
                table: "Entries");

            migrationBuilder.DropColumn(
                name: "TotalCarboHydrates",
                table: "DailyEntries");

            migrationBuilder.DropColumn(
                name: "TotalFats",
                table: "DailyEntries");

            migrationBuilder.DropColumn(
                name: "TotalProtein",
                table: "DailyEntries");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "Journals",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Journals_UserId",
                table: "Journals",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Journals_Users_UserId",
                table: "Journals",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
