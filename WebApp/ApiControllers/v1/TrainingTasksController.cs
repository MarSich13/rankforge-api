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
[Route("api/v1/[controller]")]
[Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName)]
public class TrainingTasksController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrainingTaskDto>>> Get()
    {
        var userId = User.UserId();
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var query = db.TrainingTasks.Include(x => x.Enrollment).Include(x => x.Submissions).AsQueryable();
        if (!User.IsInRole(AppRoles.Admin) && !User.IsInRole(AppRoles.Coach))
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
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = "Administrator,Coach")]
    public async Task<ActionResult<TrainingTaskDto>> Create(TrainingTaskCreateDto dto)
    {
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
}
