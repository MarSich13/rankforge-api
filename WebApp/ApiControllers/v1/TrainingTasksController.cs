using Asp.Versioning;
using App.DAL.EF;
using App.Domain;
using App.DTO.v1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Extensions;
using WebApp.Services;

namespace WebApp.ApiControllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName)]
public class TrainingTasksController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrainingTaskDto>>> GetAll()
    {
        var userId = User.UserId();
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var query = db.TrainingTasks.Include(x => x.Enrollment).Include(x => x.Submissions).AsQueryable();
        if (User.IsInRole(AppRoles.Coach))
        {
            query = query.Where(x => x.Enrollment.CoachingProgram.CoachId == userId);
        }
        else if (!User.IsInRole(AppRoles.Admin))
        {
            query = query.Where(x => x.Enrollment.StudentId == userId);
        }

        var taskRows = await query
            .OrderBy(x => x.DueAtUtc)
            .ToListAsync();

        return taskRows
            .Select(x => new TrainingTaskDto(x.Id, x.EnrollmentId, x.Title.Translate(culture), x.Instructions, x.DueAtUtc, x.Submissions.Count))
            .ToList();
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = $"{AppRoles.Admin},{AppRoles.Coach}")]
    public async Task<ActionResult<TrainingTaskDto>> Create(TrainingTaskCreateDto dto)
    {
        if (!await CanManageEnrollment(dto.EnrollmentId)) return Forbid();

        var task = new TrainingTask
        {
            EnrollmentId = dto.EnrollmentId,
            Instructions = dto.Instructions,
            DueAtUtc = dto.DueAtUtc,
            Title = { En = dto.Title.En, Et = dto.Title.Et, Ru = dto.Title.Ru }
        };
        db.TrainingTasks.Add(task);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = task.Id }, null);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TrainingTaskDto>> Get(Guid id)
    {
        var userId = User.UserId();
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var task = await db.TrainingTasks
            .Include(x => x.Enrollment)
            .Include(x => x.Submissions)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (task is null) return NotFound();
        if (!CanReadTask(task, userId)) return Forbid();

        return new TrainingTaskDto(task.Id, task.EnrollmentId, task.Title.Translate(culture), task.Instructions, task.DueAtUtc, task.Submissions.Count);
    }

    [HttpPut("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = $"{AppRoles.Admin},{AppRoles.Coach}")]
    public async Task<ActionResult<TrainingTaskDto>> Update(Guid id, TrainingTaskUpdateDto dto)
    {
        var task = await db.TrainingTasks
            .Include(x => x.Enrollment)
            .Include(x => x.Submissions)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (task is null) return NotFound();
        if (!await CanManageTask(task)) return Forbid();
        if (!await CanManageEnrollment(dto.EnrollmentId)) return Forbid();

        task.EnrollmentId = dto.EnrollmentId;
        task.Instructions = dto.Instructions;
        task.DueAtUtc = dto.DueAtUtc;
        task.Title.En = dto.Title.En;
        task.Title.Et = dto.Title.Et;
        task.Title.Ru = dto.Title.Ru;
        task.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Ok(new TrainingTaskDto(task.Id, task.EnrollmentId, task.Title.Translate(Thread.CurrentThread.CurrentUICulture.Name), task.Instructions, task.DueAtUtc, task.Submissions.Count));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = $"{AppRoles.Admin},{AppRoles.Coach}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var task = await db.TrainingTasks.Include(x => x.Submissions).FirstOrDefaultAsync(x => x.Id == id);
        if (task is null) return NotFound();
        if (!await CanManageTask(task)) return Forbid();
        if (task.Submissions.Count > 0) return Conflict("Task has submissions and cannot be deleted.");

        db.TrainingTasks.Remove(task);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:guid}/submissions")]
    public async Task<ActionResult<TaskSubmissionDto>> Submit(Guid id, TaskSubmissionCreateDto dto)
    {
        var userId = User.UserId();
        var task = await db.TrainingTasks.Include(x => x.Enrollment).FirstOrDefaultAsync(x => x.Id == id);
        if (task is null) return NotFound();
        if (!User.IsInRole(AppRoles.Admin) && task.Enrollment.StudentId != userId) return Forbid();

        var submission = new TaskSubmission { TrainingTaskId = id, Notes = dto.Notes };
        db.TaskSubmissions.Add(submission);
        await db.SaveChangesAsync();
        return new TaskSubmissionDto(submission.Id, submission.TrainingTaskId, submission.Notes, submission.Status.ToString(), submission.CreatedAtUtc);
    }

    private bool CanReadTask(TrainingTask task, Guid userId)
    {
        if (User.IsInRole(AppRoles.Admin)) return true;
        if (User.IsInRole(AppRoles.Coach))
        {
            return db.Enrollments.Any(x => x.Id == task.EnrollmentId && x.CoachingProgram.CoachId == userId);
        }

        return task.Enrollment.StudentId == userId;
    }

    private async Task<bool> CanManageEnrollment(Guid enrollmentId)
    {
        if (User.IsInRole(AppRoles.Admin)) return true;
        var userId = User.UserId();
        return await db.Enrollments.AnyAsync(x => x.Id == enrollmentId && x.CoachingProgram.CoachId == userId);
    }

    private async Task<bool> CanManageTask(TrainingTask task)
    {
        if (User.IsInRole(AppRoles.Admin)) return true;
        var userId = User.UserId();
        return await db.Enrollments.AnyAsync(x => x.Id == task.EnrollmentId && x.CoachingProgram.CoachId == userId);
    }
}
