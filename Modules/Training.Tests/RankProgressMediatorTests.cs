using App.Domain;
using App.DTO.v1;
using App.Modules.Training.Application;
using App.Modules.Training.Application.RankProgressEntries;
using Xunit;

namespace App.Modules.Training.Tests;

public class RankProgressMediatorTests
{
    [Fact]
    public async Task CreateRankProgressCommand_AllowsAssignedCoach()
    {
        await using var fixture = await TrainingModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateUserAsync(AppRoles.Coach);
        var student = await fixture.CreateUserAsync(AppRoles.Student);
        var game = await fixture.CreateGameAsync();
        var program = await fixture.CreateProgramAsync(game.Id, coach.Id);
        await fixture.CreateEnrollmentAsync(student.Id, program.Id);

        var result = await fixture.Mediator.Send(new CreateRankProgressCommand(
            new RankProgressCreateDto(student.Id, game.Id, "Gold", 1400, new DateOnly(2026, 5, 21)),
            new TrainingUserContext(coach.Id, IsAdmin: false, IsCoach: true),
            "en-US"));

        Assert.Equal(TrainingResultStatus.Success, result.Status);
        Assert.Equal(student.Id, result.Value!.StudentId);
        Assert.Equal("Gold", result.Value.RankName);
    }

    [Fact]
    public async Task ListRankProgressQuery_ScopesStudentToOwnRows()
    {
        await using var fixture = await TrainingModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateUserAsync(AppRoles.Coach);
        var student = await fixture.CreateUserAsync(AppRoles.Student);
        var otherStudent = await fixture.CreateUserAsync(AppRoles.Student);
        var game = await fixture.CreateGameAsync();
        var program = await fixture.CreateProgramAsync(game.Id, coach.Id);
        await fixture.CreateEnrollmentAsync(student.Id, program.Id);
        await fixture.CreateEnrollmentAsync(otherStudent.Id, program.Id);
        await fixture.Mediator.Send(new CreateRankProgressCommand(
            new RankProgressCreateDto(student.Id, game.Id, "Gold", 1400, new DateOnly(2026, 5, 21)),
            new TrainingUserContext(coach.Id, IsAdmin: false, IsCoach: true),
            "en-US"));
        await fixture.Mediator.Send(new CreateRankProgressCommand(
            new RankProgressCreateDto(otherStudent.Id, game.Id, "Silver", 1200, new DateOnly(2026, 5, 21)),
            new TrainingUserContext(coach.Id, IsAdmin: false, IsCoach: true),
            "en-US"));

        var rows = await fixture.Mediator.Send(new ListRankProgressQuery(
            new TrainingUserContext(student.Id, IsAdmin: false, IsCoach: false),
            "en-US"));

        Assert.Single(rows);
        Assert.Equal(student.Id, rows[0].StudentId);
    }
}
