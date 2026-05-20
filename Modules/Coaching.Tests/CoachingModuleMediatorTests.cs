using App.DTO.v1;
using App.Modules.Coaching.Application;
using App.Modules.Coaching.Application.Games;
using App.Modules.Coaching.Application.Programs;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace App.Modules.Coaching.Tests;

public class CoachingModuleMediatorTests
{
    [Fact]
    public async Task CreateGameCommand_PersistsGameThroughCoachingModule()
    {
        await using var fixture = await CoachingModuleTestFixture.CreateAsync();

        var created = await fixture.Mediator.Send(new CreateGameCommand(
            new GameCreateDto("valorant", new LangStrDto("Valorant", "Valorant ET", "Valorant RU"))));
        var games = await fixture.Mediator.Send(new ListGamesQuery("et-EE"));

        Assert.Equal("valorant", created.Slug);
        Assert.Contains(games, x => x.Id == created.Id && x.Name == "Valorant ET");
    }

    [Fact]
    public async Task DeleteCoachingProgramCommand_RemovesProgramThroughCoachingModule()
    {
        await using var fixture = await CoachingModuleTestFixture.CreateAsync();
        var coach = await fixture.CreateCoachAsync();
        var game = await fixture.Mediator.Send(new CreateGameCommand(
            new GameCreateDto("cs2", new LangStrDto("Counter-Strike 2", "Counter-Strike 2 ET", "Counter-Strike 2 RU"))));
        var program = await fixture.Mediator.Send(new CreateCoachingProgramCommand(
            new CoachingProgramCreateDto(
                game.Id,
                coach.Id,
                new LangStrDto("Aim training", "Aim training ET", "Aim training RU"),
                "Structured mechanics plan.",
                "Beginner",
                20)));

        var result = await fixture.Mediator.Send(new DeleteCoachingProgramCommand(program.Id));

        Assert.Equal(DeleteCommandResult.Deleted, result);
        Assert.Equal(0, await fixture.DbContext.CoachingPrograms.CountAsync());
    }
}
