using App.Domain;
using App.Domain.Common;
using App.DTO.v1;

namespace App.Modules.Training.Application.Mappers;

internal static class TrainingMapper
{
    public static void Apply(this LangStr value, LangStrDto dto)
    {
        value.En = dto.En;
        value.Et = dto.Et;
        value.Ru = dto.Ru;
    }

    public static TrainingTaskDto ToDto(this TrainingTask task, string culture) =>
        new(
            task.Id,
            task.EnrollmentId,
            task.Title.Translate(culture),
            task.Instructions,
            task.DueAtUtc,
            task.Submissions.Count);

    public static TaskSubmissionDto ToDto(this TaskSubmission submission) =>
        new(
            submission.Id,
            submission.TrainingTaskId,
            submission.Notes,
            submission.Status.ToString(),
            submission.CreatedAtUtc);

    public static GameplaySubmissionDto ToDto(this GameplaySubmission submission) =>
        new(
            submission.Id,
            submission.EnrollmentId,
            submission.VideoUrl,
            submission.Notes,
            submission.Status.ToString(),
            submission.Review?.Feedback);

    public static GameplayReviewDto ToDto(this GameplayReview review) =>
        new(
            review.Id,
            review.GameplaySubmissionId,
            review.CoachId,
            review.Coach.DisplayName,
            review.Feedback,
            review.ReviewVideoUrl);

    public static RankProgressDto ToDto(this RankProgress progress, string culture) =>
        new(
            progress.Id,
            progress.StudentId,
            progress.GameId,
            progress.Game.Name.Translate(culture),
            progress.RankName,
            progress.Rating,
            progress.RecordedOn);
}
