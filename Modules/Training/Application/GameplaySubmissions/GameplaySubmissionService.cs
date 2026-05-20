using App.Contracts.IntegrationEvents;
using App.DAL.EF;
using App.Domain;
using App.DTO.v1;
using App.Modules.Training.Application.Mappers;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Training.Application.GameplaySubmissions;

internal sealed class GameplaySubmissionService(AppDbContext db, IPublisher publisher) : IGameplaySubmissionService
{
    public async Task<IReadOnlyList<GameplaySubmissionDto>> GetAllAsync(TrainingUserContext user)
    {
        var query = db.GameplaySubmissions
            .Include(x => x.Enrollment)
            .Include(x => x.Review)
            .AsQueryable();

        if (user.IsCoach)
        {
            query = query.Where(x => x.Enrollment.CoachingProgram.CoachId == user.UserId);
        }
        else if (!user.IsAdmin)
        {
            query = query.Where(x => x.Enrollment.StudentId == user.UserId);
        }

        var submissions = await query.ToListAsync();
        return submissions.Select(x => x.ToDto()).ToList();
    }

    public async Task<TrainingResult<GameplaySubmissionDto>> GetAsync(Guid id, TrainingUserContext user)
    {
        var submission = await db.GameplaySubmissions
            .Include(x => x.Enrollment)
            .Include(x => x.Review)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (submission is null) return TrainingResult<GameplaySubmissionDto>.NotFound();
        if (!await CanReadSubmissionAsync(submission, user)) return TrainingResult<GameplaySubmissionDto>.Forbidden();

        return TrainingResult<GameplaySubmissionDto>.Success(submission.ToDto());
    }

    public async Task<TrainingResult<GameplaySubmissionDto>> CreateAsync(
        GameplaySubmissionCreateDto dto,
        TrainingUserContext user)
    {
        var enrollment = await db.Enrollments.FirstOrDefaultAsync(x => x.Id == dto.EnrollmentId);
        if (enrollment is null) return TrainingResult<GameplaySubmissionDto>.NotFound("Enrollment not found.");
        if (!user.IsAdmin && enrollment.StudentId != user.UserId) return TrainingResult<GameplaySubmissionDto>.Forbidden();

        var submission = new GameplaySubmission
        {
            EnrollmentId = dto.EnrollmentId,
            VideoUrl = dto.VideoUrl,
            Notes = dto.Notes
        };
        db.GameplaySubmissions.Add(submission);
        await db.SaveChangesAsync();
        await publisher.Publish(new GameplaySubmissionCreatedNotification(
            submission.Id,
            submission.EnrollmentId,
            enrollment.CoachingProgramId,
            enrollment.StudentId,
            submission.CreatedAtUtc));

        return TrainingResult<GameplaySubmissionDto>.Success(submission.ToDto());
    }

    public async Task<TrainingResult<GameplaySubmissionDto>> UpdateAsync(
        Guid id,
        GameplaySubmissionUpdateDto dto,
        TrainingUserContext user)
    {
        var submission = await db.GameplaySubmissions
            .Include(x => x.Enrollment)
            .Include(x => x.Review)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (submission is null) return TrainingResult<GameplaySubmissionDto>.NotFound();
        if (!await CanEditSubmissionAsync(submission, user)) return TrainingResult<GameplaySubmissionDto>.Forbidden();

        var enrollment = await db.Enrollments.FirstOrDefaultAsync(x => x.Id == dto.EnrollmentId);
        if (enrollment is null) return TrainingResult<GameplaySubmissionDto>.NotFound("Enrollment not found.");
        if (!user.IsAdmin && enrollment.StudentId != user.UserId) return TrainingResult<GameplaySubmissionDto>.Forbidden();

        submission.EnrollmentId = dto.EnrollmentId;
        submission.VideoUrl = dto.VideoUrl;
        submission.Notes = dto.Notes;
        submission.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return TrainingResult<GameplaySubmissionDto>.Success(submission.ToDto());
    }

    public async Task<TrainingResult<Unit>> DeleteAsync(Guid id, TrainingUserContext user)
    {
        var submission = await db.GameplaySubmissions
            .Include(x => x.Review)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (submission is null) return TrainingResult<Unit>.NotFound();
        if (!await CanEditSubmissionAsync(submission, user)) return TrainingResult<Unit>.Forbidden();

        if (submission.Review is not null)
        {
            db.GameplayReviews.Remove(submission.Review);
        }

        db.GameplaySubmissions.Remove(submission);
        await db.SaveChangesAsync();
        return TrainingResult<Unit>.Success(Unit.Value);
    }

    private async Task<bool> CanReadSubmissionAsync(GameplaySubmission submission, TrainingUserContext user)
    {
        if (user.IsAdmin) return true;
        if (user.IsCoach)
        {
            return await db.Enrollments.AnyAsync(x => x.Id == submission.EnrollmentId && x.CoachingProgram.CoachId == user.UserId);
        }

        return submission.Enrollment.StudentId == user.UserId;
    }

    private async Task<bool> CanEditSubmissionAsync(GameplaySubmission submission, TrainingUserContext user)
    {
        if (user.IsAdmin) return true;
        if (user.IsCoach) return false;

        return await db.Enrollments.AnyAsync(x => x.Id == submission.EnrollmentId && x.StudentId == user.UserId);
    }
}
