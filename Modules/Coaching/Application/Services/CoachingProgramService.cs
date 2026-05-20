using App.Contracts.DAL;
using App.Domain;
using App.DTO.v1;
using App.Modules.Coaching.Application.Mappers;

namespace App.Modules.Coaching.Application.Services;

internal sealed class CoachingProgramService(IAppUnitOfWork unitOfWork) : ICoachingProgramService
{
    public async Task<CoachingProgramEditDto?> GetAsync(Guid id)
    {
        var program = await unitOfWork.CoachingPrograms.FindWithGameAndCoachAsync(id);
        return program?.ToEditDto();
    }

    public async Task<IReadOnlyList<CoachingProgramDto>> GetAllAsync(string culture)
    {
        var programs = await unitOfWork.CoachingPrograms.AllWithGameAndCoachAsync();
        return programs.Select(x => x.ToDto(culture)).ToList();
    }

    public async Task<CoachingProgramEditDto> CreateAsync(CoachingProgramCreateDto dto)
    {
        var program = new CoachingProgram
        {
            GameId = dto.GameId,
            CoachId = dto.CoachId,
            Description = dto.Description,
            Level = ParseLevel(dto.Level),
            Price = dto.Price
        };
        program.Title.Apply(dto.Title);

        unitOfWork.CoachingPrograms.Add(program);
        await unitOfWork.SaveChangesAsync();

        return program.ToEditDto();
    }

    public async Task<CoachingProgramDto?> UpdateAsync(Guid id, CoachingProgramUpdateDto dto, string culture)
    {
        var program = await unitOfWork.CoachingPrograms.FindWithGameAndCoachAsync(id);
        if (program is null) return null;

        program.GameId = dto.GameId;
        program.CoachId = dto.CoachId;
        program.Description = dto.Description;
        program.Level = ParseLevel(dto.Level);
        program.Price = dto.Price;
        program.Title.Apply(dto.Title);
        program.UpdatedAtUtc = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync();

        program = await unitOfWork.CoachingPrograms.FindWithGameAndCoachAsync(id);
        return program?.ToDto(culture);
    }

    public async Task<DeleteCommandResult> DeleteAsync(Guid id)
    {
        var program = await unitOfWork.CoachingPrograms.FindTrackingAsync(id);
        if (program is null) return DeleteCommandResult.NotFound;

        unitOfWork.CoachingPrograms.Remove(program);
        await unitOfWork.SaveChangesAsync();
        return DeleteCommandResult.Deleted;
    }

    private static CoachingLevel ParseLevel(string value) =>
        Enum.TryParse<CoachingLevel>(value, true, out var parsed) ? parsed : CoachingLevel.Beginner;
}
