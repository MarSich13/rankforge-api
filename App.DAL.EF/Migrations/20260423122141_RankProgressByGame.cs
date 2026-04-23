using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.DAL.EF.Migrations
{
    /// <inheritdoc />
    public partial class RankProgressByGame : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RankProgressEntries_Enrollments_EnrollmentId",
                table: "RankProgressEntries");

            migrationBuilder.DropIndex(
                name: "IX_RankProgressEntries_EnrollmentId",
                table: "RankProgressEntries");

            migrationBuilder.AddColumn<Guid>(
                name: "GameId",
                table: "RankProgressEntries",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "StudentId",
                table: "RankProgressEntries",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.Sql("""
                UPDATE RankProgressEntries
                SET
                    StudentId = (
                        SELECT StudentId
                        FROM Enrollments
                        WHERE Enrollments.Id = RankProgressEntries.EnrollmentId
                    ),
                    GameId = (
                        SELECT CoachingPrograms.GameId
                        FROM Enrollments
                        INNER JOIN CoachingPrograms ON CoachingPrograms.Id = Enrollments.CoachingProgramId
                        WHERE Enrollments.Id = RankProgressEntries.EnrollmentId
                    )
                WHERE EXISTS (
                    SELECT 1
                    FROM Enrollments
                    WHERE Enrollments.Id = RankProgressEntries.EnrollmentId
                );
                """);

            migrationBuilder.DropColumn(
                name: "EnrollmentId",
                table: "RankProgressEntries");

            migrationBuilder.CreateIndex(
                name: "IX_RankProgressEntries_GameId",
                table: "RankProgressEntries",
                column: "GameId");

            migrationBuilder.CreateIndex(
                name: "IX_RankProgressEntries_StudentId",
                table: "RankProgressEntries",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_RankProgressEntries_AppUsers_StudentId",
                table: "RankProgressEntries",
                column: "StudentId",
                principalTable: "AppUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RankProgressEntries_Games_GameId",
                table: "RankProgressEntries",
                column: "GameId",
                principalTable: "Games",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RankProgressEntries_AppUsers_StudentId",
                table: "RankProgressEntries");

            migrationBuilder.DropForeignKey(
                name: "FK_RankProgressEntries_Games_GameId",
                table: "RankProgressEntries");

            migrationBuilder.DropIndex(
                name: "IX_RankProgressEntries_GameId",
                table: "RankProgressEntries");

            migrationBuilder.DropIndex(
                name: "IX_RankProgressEntries_StudentId",
                table: "RankProgressEntries");

            migrationBuilder.AddColumn<Guid>(
                name: "EnrollmentId",
                table: "RankProgressEntries",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.Sql("""
                UPDATE RankProgressEntries
                SET EnrollmentId = (
                    SELECT Enrollments.Id
                    FROM Enrollments
                    INNER JOIN CoachingPrograms ON CoachingPrograms.Id = Enrollments.CoachingProgramId
                    WHERE Enrollments.StudentId = RankProgressEntries.StudentId
                      AND CoachingPrograms.GameId = RankProgressEntries.GameId
                    LIMIT 1
                )
                WHERE EXISTS (
                    SELECT 1
                    FROM Enrollments
                    INNER JOIN CoachingPrograms ON CoachingPrograms.Id = Enrollments.CoachingProgramId
                    WHERE Enrollments.StudentId = RankProgressEntries.StudentId
                      AND CoachingPrograms.GameId = RankProgressEntries.GameId
                );
                """);

            migrationBuilder.DropColumn(
                name: "GameId",
                table: "RankProgressEntries");

            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "RankProgressEntries");

            migrationBuilder.CreateIndex(
                name: "IX_RankProgressEntries_EnrollmentId",
                table: "RankProgressEntries",
                column: "EnrollmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_RankProgressEntries_Enrollments_EnrollmentId",
                table: "RankProgressEntries",
                column: "EnrollmentId",
                principalTable: "Enrollments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
