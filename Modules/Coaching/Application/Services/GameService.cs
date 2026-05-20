using App.Contracts.DAL;
using App.Domain;
using App.DTO.v1;
using App.Modules.Coaching.Application.Mappers;

namespace App.Modules.Coaching.Application.Services;

internal sealed class GameService(IAppUnitOfWork unitOfWork) : IGameService
{
    public async Task<GameEditDto?> GetAsync(Guid id)
    {
        var game = await unitOfWork.Games.FindAsync(id);
        return game?.ToEditDto();
    }

    public async Task<IReadOnlyList<GameDto>> GetAllAsync(string culture)
    {
        var games = await unitOfWork.Games.AllOrderedAsync();
        return games.Select(x => x.ToDto(culture)).ToList();
    }

    public async Task<GameEditDto> CreateAsync(GameCreateDto dto)
    {
        var game = new Game { Slug = dto.Slug };
        game.Name.Apply(dto.Name);

        unitOfWork.Games.Add(game);
        await unitOfWork.SaveChangesAsync();

        return game.ToEditDto();
    }

    public async Task<GameDto?> UpdateAsync(Guid id, GameUpdateDto dto, string culture)
    {
        var game = await unitOfWork.Games.FindTrackingAsync(id);
        if (game is null) return null;

        game.Slug = dto.Slug;
        game.Name.Apply(dto.Name);
        game.UpdatedAtUtc = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync();
        return game.ToDto(culture);
    }

    public async Task<DeleteCommandResult> DeleteAsync(Guid id)
    {
        var game = await unitOfWork.Games.FindWithProgramsAsync(id);
        if (game is null) return DeleteCommandResult.NotFound;
        if (game.CoachingPrograms.Count > 0) return DeleteCommandResult.Conflict;

        unitOfWork.Games.Remove(game);
        await unitOfWork.SaveChangesAsync();
        return DeleteCommandResult.Deleted;
    }
}
