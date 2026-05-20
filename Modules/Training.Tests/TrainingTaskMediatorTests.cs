using App.Domain;
using App.DTO.v1;
using App.Modules.Training.Application;
using App.Modules.Training.Application.TrainingTasks;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace App.Modules.Training.Tests;

public class TrainingTaskMediatorTests
{
    [Fact]
    public async Task CreateTrainingTaskCommand_AllowsAssignedCoach()
    {
        await using var fixture = await TrainingModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateUserAsync(AppRoles.Coach);
        var student = await fixture.CreateUserAsync(AppRoles.Student);
        var game = await fixture.CreateGameAsync();
        var program = await fixture.CreateProgramAsync(game.Id, coach.Id);
        var enrollment = await fixture.CreateEnrollmentAsync(student.Id, program.Id);

        var result = await fixture.Mediator.Send(new CreateTrainingTaskCommand(
            new TrainingTaskCreateDto(
                enrollment.Id,
                new LangStrDto("Aim routine", "Aim routine ET", "Aim routine RU"),
                "Practice for 20 minutes.",
                DateTime.UtcNow.AddDays(1)),
            new TrainingUserContext(coach.Id, IsAdmin: false, IsCoach: true),
            "et-EE"));

        Assert.Equal(TrainingResultStatus.Success, result.Status);
        Assert.Equal("Aim routine ET", result.Value!.Title);
        Assert.Equal(1, await fixture.DbContext.TrainingTasks.CountAsync());
    }

    [Fact]
    public async Task CreateTrainingTaskCommand_ForbidsOtherCoach()
    {
        await using var fixture = await TrainingModuleTestFixture.CreateAsync();
        var assignedCoach = await fixture.CreateUserAsync(AppRoles.Coach);
        var otherCoach = await fixture.CreateUserAsync(AppRoles.Coach);
        var student = await fixture.CreateUserAsync(AppRoles.Student);
        var game = await fixture.CreateGameAsync();
        var program = await fixture.CreateProgramAsync(game.Id, assignedCoach.Id);
        var enrollment = await fixture.CreateEnrollmentAsync(student.Id, program.Id);

        var result = await fixture.Mediator.Send(new CreateTrainingTaskCommand(
            new TrainingTaskCreateDto(
                enrollment.Id,
                new LangStrDto("Aim routine", "Aim routine ET", "Aim routine RU"),
                "Practice for 20 minutes.",
                DateTime.UtcNow.AddDays(1)),
            new TrainingUserContext(otherCoach.Id, IsAdmin: false, IsCoach: true),
            "en-US"));

        Assert.Equal(TrainingResultStatus.Forbidden, result.Status);
        Assert.Equal(0, await fixture.DbContext.TrainingTasks.CountAsync());
    }

    [Fact]
    public async Task SubmitTrainingTaskCommand_AllowsAssignedStudent()
    {
        await using var fixture = await TrainingModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateUserAsync(AppRoles.Coach);
        var student = await fixture.CreateUserAsync(AppRoles.Student);
        var game = await fixture.CreateGameAsync();
        var program = await fixture.CreateProgramAsync(game.Id, coach.Id);
        var enrollment = await fixture.CreateEnrollmentAsync(student.Id, program.Id);
        var create = await fixture.Mediator.Send(new CreateTrainingTaskCommand(
            new TrainingTaskCreateDto(
                enrollment.Id,
                new LangStrDto("Review", "Review ET", "Review RU"),
                "Submit notes.",
                null),
            new TrainingUserContext(coach.Id, IsAdmin: false, IsCoach: true),
            "en-US"));

        var result = await fixture.Mediator.Send(new SubmitTrainingTaskCommand(
            create.Value!.Id,
            new TaskSubmissionCreateDto("Done."),
            new TrainingUserContext(student.Id, IsAdmin: false, IsCoach: false)));

        Assert.Equal(TrainingResultStatus.Success, result.Status);
        Assert.Equal("Done.", result.Value!.Notes);
        Assert.Equal(1, await fixture.DbContext.TaskSubmissions.CountAsync());
    }
}
