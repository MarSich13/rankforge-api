using App.Contracts.IntegrationEvents;
using Xunit;

namespace App.Modules.Coaching.Tests;

public class GameplaySubmissionCreatedHandlerTests
{
    [Fact]
    public async Task GameplaySubmissionCreatedNotification_IsHandledByCoachingModule()
    {
        await using var fixture = await CoachingModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateCoachAsync();
        var game = await fixture.CreateGameAsync();
        var program = await fixture.CreateProgramAsync(game.Id, coach.Id);

        await fixture.Mediator.Publish(new GameplaySubmissionCreatedNotification(
            Guid.NewGuid(),
            Guid.NewGuid(),
            program.Id,
            Guid.NewGuid(),
            DateTime.UtcNow));
    }
}
