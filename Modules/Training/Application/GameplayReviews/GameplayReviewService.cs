using App.DAL.EF;
using App.Domain;
using App.DTO.v1;
using App.Modules.Training.Application.Mappers;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Training.Application.GameplayReviews;

internal sealed class GameplayReviewService(AppDbContext db) : IGameplayReviewService
{
    public async Task<IReadOnlyList<GameplayReviewDto>> GetAllAsync(TrainingUserContext user)
    {
        var query = BaseQuery();
        if (user.IsCoach)
        {
            query = query.Where(x => x.GameplaySubmission.Enrollment.CoachingProgram.CoachId == user.UserId);
        }
        else if (!user.IsAdmin)
        {
            query = query.Where(x => x.GameplaySubmission.Enrollment.StudentId == user.UserId);
        }

        var reviews = await query.OrderByDescending(x => x.CreatedAtUtc).ToListAsync();
        return reviews.Select(x => x.ToDto()).ToList();
    }

    public async Task<TrainingResult<GameplayReviewDto>> GetAsync(Guid id, TrainingUserContext user)
    {
        var review = await BaseQuery().FirstOrDefaultAsync(x => x.Id == id);
        if (review is null) return TrainingResult<GameplayReviewDto>.NotFound();
        if (!CanRead(review, user)) return TrainingResult<GameplayReviewDto>.Forbidden();
        return TrainingResult<GameplayReviewDto>.Success(review.ToDto());
    }

    public async Task<TrainingResult<GameplayReviewDto>> CreateAsync(GameplayReviewCreateDto dto, TrainingUserContext user)
    {
        var submission = await db.GameplaySubmissions
            .Include(x => x.Enrollment)
            .ThenInclude(x => x.CoachingProgram)
            .Include(x => x.Review)
            .FirstOrDefaultAsync(x => x.Id == dto.GameplaySubmissionId);
        if (submission is null) return TrainingResult<GameplayReviewDto>.NotFound("Submission not found.");
        if (submission.Review is not null) return TrainingResult<GameplayReviewDto>.Conflict("Submission already has a review.");
        if (!CanManage(submission, user)) return TrainingResult<GameplayReviewDto>.Forbidden();

        var review = new GameplayReview
        {
            GameplaySubmissionId = submission.Id,
            CoachId = user.UserId,
            Feedback = dto.Feedback,
            ReviewVideoUrl = dto.ReviewVideoUrl
        };
        db.GameplayReviews.Add(review);
        submission.Status = SubmissionStatus.Reviewed;
        await db.SaveChangesAsync();

        var created = await BaseQuery().FirstAsync(x => x.Id == review.Id);
        return TrainingResult<GameplayReviewDto>.Success(created.ToDto());
    }

    public async Task<TrainingResult<GameplayReviewDto>> UpdateAsync(Guid id, GameplayReviewUpdateDto dto, TrainingUserContext user)
    {
        var review = await BaseQuery().FirstOrDefaultAsync(x => x.Id == id);
        if (review is null) return TrainingResult<GameplayReviewDto>.NotFound();
        if (!CanManage(review.GameplaySubmission, user)) return TrainingResult<GameplayReviewDto>.Forbidden();

        review.Feedback = dto.Feedback;
        review.ReviewVideoUrl = dto.ReviewVideoUrl;
        review.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return TrainingResult<GameplayReviewDto>.Success(review.ToDto());
    }

    public async Task<TrainingResult<Unit>> DeleteAsync(Guid id, TrainingUserContext user)
    {
        var review = await BaseQuery().FirstOrDefaultAsync(x => x.Id == id);
        if (review is null) return TrainingResult<Unit>.NotFound();
        if (!CanManage(review.GameplaySubmission, user)) return TrainingResult<Unit>.Forbidden();

        db.GameplayReviews.Remove(review);
        await db.SaveChangesAsync();
        return TrainingResult<Unit>.Success(Unit.Value);
    }

    private IQueryable<GameplayReview> BaseQuery() => db.GameplayReviews
        .Include(x => x.Coach)
        .Include(x => x.GameplaySubmission)
        .ThenInclude(x => x.Enrollment)
        .ThenInclude(x => x.CoachingProgram);

    private static bool CanRead(GameplayReview review, TrainingUserContext user) =>
        user.IsAdmin ||
        review.GameplaySubmission.Enrollment.StudentId == user.UserId ||
        (user.IsCoach && review.GameplaySubmission.Enrollment.CoachingProgram.CoachId == user.UserId);

    private static bool CanManage(GameplaySubmission submission, TrainingUserContext user) =>
        user.IsAdmin ||
        (user.IsCoach && submission.Enrollment.CoachingProgram.CoachId == user.UserId);
}
