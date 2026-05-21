using App.DAL.EF;
using App.DTO.v1;
using App.Modules.Training.Application.Mappers;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Training.Application.RankProgressEntries;

internal sealed class RankProgressService(AppDbContext db) : IRankProgressService
{
    public async Task<IReadOnlyList<RankProgressDto>> GetAllAsync(TrainingUserContext user, string culture)
    {
        var query = ScopedQuery(user);
        var rows = await query.OrderByDescending(x => x.RecordedOn).ToListAsync();
        return rows.Select(x => x.ToDto(culture)).ToList();
    }

    public async Task<TrainingResult<RankProgressDto>> GetAsync(Guid id, TrainingUserContext user, string culture)
    {
        var progress = await ScopedQuery(user).FirstOrDefaultAsync(x => x.Id == id);
        return progress is null
            ? TrainingResult<RankProgressDto>.NotFound()
            : TrainingResult<RankProgressDto>.Success(progress.ToDto(culture));
    }

    public async Task<TrainingResult<RankProgressDto>> CreateAsync(RankProgressCreateDto dto, TrainingUserContext user, string culture)
    {
        if (!await CanManageStudentAsync(dto.StudentId, user)) return TrainingResult<RankProgressDto>.Forbidden();
        if (!await db.Games.AnyAsync(x => x.Id == dto.GameId)) return TrainingResult<RankProgressDto>.NotFound("Game not found.");

        var progress = new App.Domain.RankProgress
        {
            StudentId = dto.StudentId,
            GameId = dto.GameId,
            RankName = dto.RankName,
            Rating = dto.Rating,
            RecordedOn = dto.RecordedOn
        };
        db.RankProgressEntries.Add(progress);
        await db.SaveChangesAsync();

        var created = await BaseQuery().FirstAsync(x => x.Id == progress.Id);
        return TrainingResult<RankProgressDto>.Success(created.ToDto(culture));
    }

    public async Task<TrainingResult<RankProgressDto>> UpdateAsync(Guid id, RankProgressUpdateDto dto, TrainingUserContext user, string culture)
    {
        var progress = await BaseQuery().FirstOrDefaultAsync(x => x.Id == id);
        if (progress is null) return TrainingResult<RankProgressDto>.NotFound();
        if (!await CanManageStudentAsync(progress.StudentId, user) || !await CanManageStudentAsync(dto.StudentId, user))
        {
            return TrainingResult<RankProgressDto>.Forbidden();
        }
        if (!await db.Games.AnyAsync(x => x.Id == dto.GameId)) return TrainingResult<RankProgressDto>.NotFound("Game not found.");

        progress.StudentId = dto.StudentId;
        progress.GameId = dto.GameId;
        progress.RankName = dto.RankName;
        progress.Rating = dto.Rating;
        progress.RecordedOn = dto.RecordedOn;
        progress.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return TrainingResult<RankProgressDto>.Success(progress.ToDto(culture));
    }

    public async Task<TrainingResult<Unit>> DeleteAsync(Guid id, TrainingUserContext user)
    {
        var progress = await db.RankProgressEntries.FirstOrDefaultAsync(x => x.Id == id);
        if (progress is null) return TrainingResult<Unit>.NotFound();
        if (!await CanManageStudentAsync(progress.StudentId, user)) return TrainingResult<Unit>.Forbidden();

        db.RankProgressEntries.Remove(progress);
        await db.SaveChangesAsync();
        return TrainingResult<Unit>.Success(Unit.Value);
    }

    private IQueryable<App.Domain.RankProgress> ScopedQuery(TrainingUserContext user)
    {
        var query = BaseQuery();
        if (user.IsCoach)
        {
            query = query.Where(x => db.Enrollments.Any(e => e.StudentId == x.StudentId && e.CoachingProgram.CoachId == user.UserId));
        }
        else if (!user.IsAdmin)
        {
            query = query.Where(x => x.StudentId == user.UserId);
        }

        return query;
    }

    private IQueryable<App.Domain.RankProgress> BaseQuery() => db.RankProgressEntries
        .Include(x => x.Game);

    private async Task<bool> CanManageStudentAsync(Guid studentId, TrainingUserContext user)
    {
        if (user.IsAdmin) return true;
        if (!user.IsCoach) return false;

        return await db.Enrollments.AnyAsync(x => x.StudentId == studentId && x.CoachingProgram.CoachId == user.UserId);
    }
}
