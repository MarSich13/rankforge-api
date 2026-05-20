using App.Domain;
using App.DTO.v1;
using App.Modules.Training.Application;
using App.Modules.Training.Application.GameplaySubmissions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace App.Modules.Training.Tests;

public class GameplaySubmissionMediatorTests
{
    [Fact]
    public async Task CreateGameplaySubmissionCommand_AllowsAssignedStudent()
    {
        await using var fixture = await TrainingModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateUserAsync(AppRoles.Coach);
        var student = await fixture.CreateUserAsync(AppRoles.Student);
        var game = await fixture.CreateGameAsync();
        var program = await fixture.CreateProgramAsync(game.Id, coach.Id);
        var enrollment = await fixture.CreateEnrollmentAsync(student.Id, program.Id);

        var result = await fixture.Mediator.Send(new CreateGameplaySubmissionCommand(
            new GameplaySubmissionCreateDto(enrollment.Id, "https://example.com/replay", "Please review."),
            new TrainingUserContext(student.Id, IsAdmin: false, IsCoach: false)));

        Assert.Equal(TrainingResultStatus.Success, result.Status);
        Assert.Equal("https://example.com/replay", result.Value!.VideoUrl);
        Assert.Equal(1, await fixture.DbContext.GameplaySubmissions.CountAsync());
    }

    [Fact]
    public async Task CreateGameplaySubmissionCommand_ForbidsOtherStudent()
    {
        await using var fixture = await TrainingModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateUserAsync(AppRoles.Coach);
        var student = await fixture.CreateUserAsync(AppRoles.Student);
        var otherStudent = await fixture.CreateUserAsync(AppRoles.Student);
        var game = await fixture.CreateGameAsync();
        var program = await fixture.CreateProgramAsync(game.Id, coach.Id);
        var enrollment = await fixture.CreateEnrollmentAsync(student.Id, program.Id);

        var result = await fixture.Mediator.Send(new CreateGameplaySubmissionCommand(
            new GameplaySubmissionCreateDto(enrollment.Id, "https://example.com/replay", "Please review."),
            new TrainingUserContext(otherStudent.Id, IsAdmin: false, IsCoach: false)));

        Assert.Equal(TrainingResultStatus.Forbidden, result.Status);
        Assert.Equal(0, await fixture.DbContext.GameplaySubmissions.CountAsync());
    }

    [Fact]
    public async Task GetGameplaySubmissionQuery_AllowsAssignedCoachButUpdateForbidsCoach()
    {
        await using var fixture = await TrainingModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateUserAsync(AppRoles.Coach);
        var student = await fixture.CreateUserAsync(AppRoles.Student);
        var game = await fixture.CreateGameAsync();
        var program = await fixture.CreateProgramAsync(game.Id, coach.Id);
        var enrollment = await fixture.CreateEnrollmentAsync(student.Id, program.Id);
        var create = await fixture.Mediator.Send(new CreateGameplaySubmissionCommand(
            new GameplaySubmissionCreateDto(enrollment.Id, "https://example.com/replay", "Please review."),
            new TrainingUserContext(student.Id, IsAdmin: false, IsCoach: false)));
        var coachContext = new TrainingUserContext(coach.Id, IsAdmin: false, IsCoach: true);

        var read = await fixture.Mediator.Send(new GetGameplaySubmissionQuery(create.Value!.Id, coachContext));
        var update = await fixture.Mediator.Send(new UpdateGameplaySubmissionCommand(
            create.Value.Id,
            new GameplaySubmissionUpdateDto(enrollment.Id, "https://example.com/updated", "Updated."),
            coachContext));

        Assert.Equal(TrainingResultStatus.Success, read.Status);
        Assert.Equal(TrainingResultStatus.Forbidden, update.Status);
    }

    [Fact]
    public async Task DeleteGameplaySubmissionCommand_RemovesAttachedReview()
    {
        await using var fixture = await TrainingModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateUserAsync(AppRoles.Coach);
        var student = await fixture.CreateUserAsync(AppRoles.Student);
        var game = await fixture.CreateGameAsync();
        var program = await fixture.CreateProgramAsync(game.Id, coach.Id);
        var enrollment = await fixture.CreateEnrollmentAsync(student.Id, program.Id);
        var create = await fixture.Mediator.Send(new CreateGameplaySubmissionCommand(
            new GameplaySubmissionCreateDto(enrollment.Id, "https://example.com/replay", "Please review."),
            new TrainingUserContext(student.Id, IsAdmin: false, IsCoach: false)));
        fixture.DbContext.GameplayReviews.Add(new GameplayReview
        {
            GameplaySubmissionId = create.Value!.Id,
            CoachId = coach.Id,
            Feedback = "Good progress."
        });
        await fixture.DbContext.SaveChangesAsync();

        var result = await fixture.Mediator.Send(new DeleteGameplaySubmissionCommand(
            create.Value.Id,
            new TrainingUserContext(student.Id, IsAdmin: false, IsCoach: false)));

        Assert.Equal(TrainingResultStatus.Success, result.Status);
        Assert.Equal(0, await fixture.DbContext.GameplaySubmissions.CountAsync());
        Assert.Equal(0, await fixture.DbContext.GameplayReviews.CountAsync());
    }
}
