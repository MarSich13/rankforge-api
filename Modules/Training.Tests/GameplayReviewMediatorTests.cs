using App.Domain;
using App.DTO.v1;
using App.Modules.Training.Application;
using App.Modules.Training.Application.GameplayReviews;
using App.Modules.Training.Application.GameplaySubmissions;
using Xunit;

namespace App.Modules.Training.Tests;

public class GameplayReviewMediatorTests
{
    [Fact]
    public async Task CreateGameplayReviewCommand_AllowsAssignedCoach()
    {
        await using var fixture = await TrainingModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateUserAsync(AppRoles.Coach);
        var student = await fixture.CreateUserAsync(AppRoles.Student);
        var game = await fixture.CreateGameAsync();
        var program = await fixture.CreateProgramAsync(game.Id, coach.Id);
        var enrollment = await fixture.CreateEnrollmentAsync(student.Id, program.Id);
        var submission = await fixture.Mediator.Send(new CreateGameplaySubmissionCommand(
            new GameplaySubmissionCreateDto(enrollment.Id, "https://example.com/replay", "Review me."),
            new TrainingUserContext(student.Id, IsAdmin: false, IsCoach: false)));
        fixture.DbContext.ChangeTracker.Clear();

        var result = await fixture.Mediator.Send(new CreateGameplayReviewCommand(
            new GameplayReviewCreateDto(submission.Value!.Id, "Solid improvement.", "https://example.com/review"),
            new TrainingUserContext(coach.Id, IsAdmin: false, IsCoach: true)));

        Assert.Equal(TrainingResultStatus.Success, result.Status);
        Assert.Equal(coach.Id, result.Value!.CoachId);
        Assert.Equal("Solid improvement.", result.Value.Feedback);
    }

    [Fact]
    public async Task CreateGameplayReviewCommand_ForbidsUnassignedCoach()
    {
        await using var fixture = await TrainingModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateUserAsync(AppRoles.Coach);
        var otherCoach = await fixture.CreateUserAsync(AppRoles.Coach);
        var student = await fixture.CreateUserAsync(AppRoles.Student);
        var game = await fixture.CreateGameAsync();
        var program = await fixture.CreateProgramAsync(game.Id, coach.Id);
        var enrollment = await fixture.CreateEnrollmentAsync(student.Id, program.Id);
        var submission = await fixture.Mediator.Send(new CreateGameplaySubmissionCommand(
            new GameplaySubmissionCreateDto(enrollment.Id, "https://example.com/replay", "Review me."),
            new TrainingUserContext(student.Id, IsAdmin: false, IsCoach: false)));

        var result = await fixture.Mediator.Send(new CreateGameplayReviewCommand(
            new GameplayReviewCreateDto(submission.Value!.Id, "Nope.", null),
            new TrainingUserContext(otherCoach.Id, IsAdmin: false, IsCoach: true)));

        Assert.Equal(TrainingResultStatus.Forbidden, result.Status);
    }
}
