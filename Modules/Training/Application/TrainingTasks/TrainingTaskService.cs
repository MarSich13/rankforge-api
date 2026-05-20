using App.DAL.EF;
using App.Domain;
using App.DTO.v1;
using App.Modules.Training.Application.Mappers;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace App.Modules.Training.Application.TrainingTasks;

internal sealed class TrainingTaskService(AppDbContext db) : ITrainingTaskService
{
    public async Task<IReadOnlyList<TrainingTaskDto>> GetAllAsync(TrainingUserContext user, string culture)
    {
        var query = db.TrainingTasks
            .Include(x => x.Enrollment)
            .Include(x => x.Submissions)
            .AsQueryable();

        if (user.IsCoach)
        {
            query = query.Where(x => x.Enrollment.CoachingProgram.CoachId == user.UserId);
        }
        else if (!user.IsAdmin)
        {
            query = query.Where(x => x.Enrollment.StudentId == user.UserId);
        }

        var taskRows = await query
            .OrderBy(x => x.DueAtUtc)
            .ToListAsync();

        return taskRows.Select(x => x.ToDto(culture)).ToList();
    }

    public async Task<TrainingResult<TrainingTaskDto>> GetAsync(Guid id, TrainingUserContext user, string culture)
    {
        var task = await db.TrainingTasks
            .Include(x => x.Enrollment)
            .Include(x => x.Submissions)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (task is null) return TrainingResult<TrainingTaskDto>.NotFound();
        if (!await CanReadTaskAsync(task, user)) return TrainingResult<TrainingTaskDto>.Forbidden();

        return TrainingResult<TrainingTaskDto>.Success(task.ToDto(culture));
    }

    public async Task<TrainingResult<TrainingTaskDto>> CreateAsync(
        TrainingTaskCreateDto dto,
        TrainingUserContext user,
        string culture)
    {
        if (!await CanManageEnrollmentAsync(dto.EnrollmentId, user)) return TrainingResult<TrainingTaskDto>.Forbidden();

        var task = new TrainingTask
        {
            EnrollmentId = dto.EnrollmentId,
            Instructions = dto.Instructions,
            DueAtUtc = dto.DueAtUtc
        };
        task.Title.Apply(dto.Title);

        db.TrainingTasks.Add(task);
        await db.SaveChangesAsync();

        return TrainingResult<TrainingTaskDto>.Success(task.ToDto(culture));
    }

    public async Task<TrainingResult<TrainingTaskDto>> UpdateAsync(
        Guid id,
        TrainingTaskUpdateDto dto,
        TrainingUserContext user,
        string culture)
    {
        var task = await db.TrainingTasks
            .Include(x => x.Enrollment)
            .Include(x => x.Submissions)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (task is null) return TrainingResult<TrainingTaskDto>.NotFound();
        if (!await CanManageTaskAsync(task, user)) return TrainingResult<TrainingTaskDto>.Forbidden();
        if (!await CanManageEnrollmentAsync(dto.EnrollmentId, user)) return TrainingResult<TrainingTaskDto>.Forbidden();

        task.EnrollmentId = dto.EnrollmentId;
        task.Instructions = dto.Instructions;
        task.DueAtUtc = dto.DueAtUtc;
        task.Title.Apply(dto.Title);
        task.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return TrainingResult<TrainingTaskDto>.Success(task.ToDto(culture));
    }

    public async Task<TrainingResult<Unit>> DeleteAsync(Guid id, TrainingUserContext user)
    {
        var task = await db.TrainingTasks
            .Include(x => x.Submissions)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (task is null) return TrainingResult<Unit>.NotFound();
        if (!await CanManageTaskAsync(task, user)) return TrainingResult<Unit>.Forbidden();
        if (task.Submissions.Count > 0)
        {
            return TrainingResult<Unit>.Conflict("Task has submissions and cannot be deleted.");
        }

        db.TrainingTasks.Remove(task);
        await db.SaveChangesAsync();
        return TrainingResult<Unit>.Success(Unit.Value);
    }

    public async Task<TrainingResult<TaskSubmissionDto>> SubmitAsync(
        Guid id,
        TaskSubmissionCreateDto dto,
        TrainingUserContext user)
    {
        var task = await db.TrainingTasks
            .Include(x => x.Enrollment)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (task is null) return TrainingResult<TaskSubmissionDto>.NotFound();
        if (!user.IsAdmin && task.Enrollment.StudentId != user.UserId) return TrainingResult<TaskSubmissionDto>.Forbidden();

        var submission = new TaskSubmission { TrainingTaskId = id, Notes = dto.Notes };
        db.TaskSubmissions.Add(submission);
        await db.SaveChangesAsync();

        return TrainingResult<TaskSubmissionDto>.Success(submission.ToDto());
    }

    private async Task<bool> CanReadTaskAsync(TrainingTask task, TrainingUserContext user)
    {
        if (user.IsAdmin) return true;
        if (user.IsCoach)
        {
            return await db.Enrollments.AnyAsync(x => x.Id == task.EnrollmentId && x.CoachingProgram.CoachId == user.UserId);
        }

        return task.Enrollment.StudentId == user.UserId;
    }

    private async Task<bool> CanManageEnrollmentAsync(Guid enrollmentId, TrainingUserContext user)
    {
        if (user.IsAdmin) return true;
        if (!user.IsCoach) return false;

        return await db.Enrollments.AnyAsync(x => x.Id == enrollmentId && x.CoachingProgram.CoachId == user.UserId);
    }

    private async Task<bool> CanManageTaskAsync(TrainingTask task, TrainingUserContext user)
    {
        if (user.IsAdmin) return true;
        if (!user.IsCoach) return false;

        return await db.Enrollments.AnyAsync(x => x.Id == task.EnrollmentId && x.CoachingProgram.CoachId == user.UserId);
    }
}
