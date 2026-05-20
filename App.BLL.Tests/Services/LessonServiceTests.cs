using App.BLL.Services;
using App.BLL.Tests;
using App.DAL.EF;
using App.DTO.v1;
using Xunit;

namespace App.BLL.Tests.Services;

public class LessonServiceTests
{
    [Fact]
    public async Task GetAllAsync_FiltersByCoachingProgram()
    {
        await using var fixture = await BllTestFixture.CreateAsync();
        var coach = await fixture.CreateCoachAsync();
        var firstGame = await fixture.CreateGameAsync("dota");
        var secondGame = await fixture.CreateGameAsync("lol");
        var firstProgram = await fixture.CreateProgramAsync(firstGame.Id, coach.Id, "First program");
        var secondProgram = await fixture.CreateProgramAsync(secondGame.Id, coach.Id, "Second program");
        var service = new LessonService(new AppUnitOfWork(fixture.DbContext));

        await service.CreateAsync(new LessonCreateDto(
            firstProgram.Id,
            new LangStrDto("Map control", "Map control ET", "Map control RU"),
            "Watch replay timings.",
            DateTime.UtcNow.AddDays(1)));
        await service.CreateAsync(new LessonCreateDto(
            secondProgram.Id,
            new LangStrDto("Drafting", "Drafting ET", "Drafting RU"),
            "Compare draft openings.",
            DateTime.UtcNow.AddDays(2)));

        var lessons = await service.GetAllAsync("en-US", firstProgram.Id);

        Assert.Single(lessons);
        Assert.Equal(firstProgram.Id, lessons[0].CoachingProgramId);
        Assert.Equal("Map control", lessons[0].Title);
    }
}
