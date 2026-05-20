using App.DTO.v1;

namespace App.BLL.Contracts;

public interface IGameService
{
    Task<GameEditDto?> GetAsync(Guid id);
    Task<IReadOnlyList<GameDto>> GetAllAsync(string culture);
    Task<GameEditDto> CreateAsync(GameCreateDto dto);
    Task<GameDto?> UpdateAsync(Guid id, GameUpdateDto dto, string culture);
    Task<DeleteResult> DeleteAsync(Guid id);
}
