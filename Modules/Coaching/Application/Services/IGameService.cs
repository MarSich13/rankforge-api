using App.DTO.v1;

namespace App.Modules.Coaching.Application.Services;

internal interface IGameService
{
    Task<GameEditDto?> GetAsync(Guid id);
    Task<IReadOnlyList<GameDto>> GetAllAsync(string culture);
    Task<GameEditDto> CreateAsync(GameCreateDto dto);
    Task<GameDto?> UpdateAsync(Guid id, GameUpdateDto dto, string culture);
    Task<DeleteCommandResult> DeleteAsync(Guid id);
}
