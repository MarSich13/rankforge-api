using App.BLL.Contracts;
using App.BLL.Services;
using App.BLL.Tests;
using App.DAL.EF;
using App.DTO.v1;
using Xunit;

namespace App.BLL.Tests.Services;

public class GameServiceTests
{
    [Fact]
    public async Task CreateAsync_PersistsGameWithTranslatedName()
    {
        await using var fixture = await BllTestFixture.CreateAsync();
        var service = new GameService(new AppUnitOfWork(fixture.DbContext));

        var created = await service.CreateAsync(new GameCreateDto(
            "valorant",
            new LangStrDto("Valorant", "Valorant ET", "Valorant RU")));
        var games = await service.GetAllAsync("et-EE");

        Assert.Equal("valorant", created.Slug);
        Assert.Contains(games, x => x.Id == created.Id && x.Name == "Valorant ET");
    }

    [Fact]
    public async Task DeleteAsync_ReturnsConflict_WhenGameHasCoachingPrograms()
    {
        await using var fixture = await BllTestFixture.CreateAsync();
        var coach = await fixture.CreateCoachAsync();
        var game = await fixture.CreateGameAsync("cs2");
        await fixture.CreateProgramAsync(game.Id, coach.Id);
        var service = new GameService(new AppUnitOfWork(fixture.DbContext));

        var result = await service.DeleteAsync(game.Id);

        Assert.Equal(DeleteResult.Conflict, result);
        Assert.NotNull(await fixture.DbContext.Games.FindAsync(game.Id));
    }
}
