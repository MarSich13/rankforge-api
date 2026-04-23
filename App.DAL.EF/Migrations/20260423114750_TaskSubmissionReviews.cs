using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.DAL.EF.Migrations
{
    /// <inheritdoc />
    public partial class TaskSubmissionReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CoachFeedback",
                table: "TaskSubmissions",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAtUtc",
                table: "TaskSubmissions",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReviewedByCoachId",
                table: "TaskSubmissions",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaskSubmissions_ReviewedByCoachId",
                table: "TaskSubmissions",
                column: "ReviewedByCoachId");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskSubmissions_AppUsers_ReviewedByCoachId",
                table: "TaskSubmissions",
                column: "ReviewedByCoachId",
                principalTable: "AppUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaskSubmissions_AppUsers_ReviewedByCoachId",
                table: "TaskSubmissions");

            migrationBuilder.DropIndex(
                name: "IX_TaskSubmissions_ReviewedByCoachId",
                table: "TaskSubmissions");

            migrationBuilder.DropColumn(
                name: "CoachFeedback",
                table: "TaskSubmissions");

            migrationBuilder.DropColumn(
                name: "ReviewedAtUtc",
                table: "TaskSubmissions");

            migrationBuilder.DropColumn(
                name: "ReviewedByCoachId",
                table: "TaskSubmissions");
        }
    }
}
