using App.DAL.EF;
using App.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApp.Extensions;
using WebApp.Helpers;
using WebApp.ViewModels;

namespace WebApp.Controllers;

[Authorize]
public class CoachingController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = User.UserId();
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var enrollmentRows = await db.Enrollments
            .Where(x => x.StudentId == userId)
            .Include(x => x.CoachingProgram).ThenInclude(x => x.Game)
            .Include(x => x.CoachingProgram).ThenInclude(x => x.Coach)
            .OrderBy(x => x.CoachingProgram.Title.En)
            .ToListAsync();
        var taskRows = await db.TrainingTasks
            .Where(x => x.Enrollment.StudentId == userId)
            .Include(x => x.Enrollment).ThenInclude(x => x.CoachingProgram)
            .Include(x => x.Submissions)
            .OrderBy(x => x.DueAtUtc)
            .ToListAsync();
        var gameplayRows = await db.GameplaySubmissions
            .Where(x => x.Enrollment.StudentId == userId)
            .Include(x => x.Enrollment).ThenInclude(x => x.CoachingProgram)
            .Include(x => x.Review)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync();
        var progressRows = await db.RankProgressEntries
            .Where(x => x.StudentId == userId)
            .Include(x => x.Game)
            .OrderByDescending(x => x.RecordedOn)
            .ToListAsync();

        var model = new StudentCoachingIndexViewModel
        {
            Enrollments = enrollmentRows.Select(x => new StudentEnrollmentViewModel
            {
                Id = x.Id,
                Program = x.CoachingProgram.Title.Translate(culture),
                Game = x.CoachingProgram.Game.Name.Translate(culture),
                Coach = x.CoachingProgram.Coach.DisplayName,
                Status = DisplayText.For(x.Status)
            }).ToList(),
            Tasks = taskRows.Select(x => new StudentTaskViewModel
            {
                Id = x.Id,
                Title = x.Title.Translate(culture),
                Instructions = x.Instructions,
                DueAtUtc = x.DueAtUtc,
                Submissions = x.Submissions
                    .OrderByDescending(s => s.CreatedAtUtc)
                    .Select(s => new StudentTaskSubmissionViewModel
                    {
                        Notes = s.Notes,
                        Status = DisplayText.For(s.Status),
                        CoachFeedback = s.CoachFeedback,
                        ReviewedAtUtc = s.ReviewedAtUtc,
                        CreatedAtUtc = s.CreatedAtUtc
                    })
                    .ToList()
            }).ToList(),
            GameplaySubmissions = gameplayRows.Select(x => new StudentGameplaySubmissionViewModel
            {
                Id = x.Id,
                Program = x.Enrollment.CoachingProgram.Title.Translate(culture),
                VideoUrl = x.VideoUrl,
                Notes = x.Notes,
                Status = DisplayText.For(x.Status),
                Feedback = x.Review?.Feedback,
                ReviewVideoUrl = x.Review?.ReviewVideoUrl,
                CreatedAtUtc = x.CreatedAtUtc
            }).ToList(),
            RankProgress = progressRows.Select(x => new StudentRankProgressViewModel
            {
                Game = x.Game.Name.Translate(culture),
                RankName = x.RankName,
                Rating = x.Rating,
                RecordedOn = x.RecordedOn
            }).ToList()
        };

        return View(model);
    }

    public async Task<IActionResult> SubmitTask(Guid id)
    {
        var task = await db.TrainingTasks
            .Include(x => x.Enrollment)
            .FirstOrDefaultAsync(x => x.Id == id && x.Enrollment.StudentId == User.UserId());
        if (task is null) return NotFound();

        return View(new StudentTaskSubmitViewModel
        {
            TaskId = task.Id,
            TaskTitle = task.Title.Translate(Thread.CurrentThread.CurrentUICulture.Name)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitTask(Guid id, StudentTaskSubmitViewModel model)
    {
        if (id != model.TaskId) return BadRequest();
        var task = await db.TrainingTasks
            .Include(x => x.Enrollment)
            .FirstOrDefaultAsync(x => x.Id == id && x.Enrollment.StudentId == User.UserId());
        if (task is null) return NotFound();
        if (!ModelState.IsValid)
        {
            model.TaskTitle = task.Title.Translate(Thread.CurrentThread.CurrentUICulture.Name);
            return View(model);
        }

        db.TaskSubmissions.Add(new TaskSubmission
        {
            TrainingTaskId = task.Id,
            Notes = model.Notes
        });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> SubmitGameplay()
    {
        return View(await BuildGameplayCreateModel(new StudentGameplayCreateViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitGameplay(StudentGameplayCreateViewModel model)
    {
        var ownsEnrollment = await db.Enrollments.AnyAsync(x =>
            x.Id == model.EnrollmentId &&
            x.StudentId == User.UserId() &&
            x.Status == EnrollmentStatus.Active);
        if (!ownsEnrollment) ModelState.AddModelError(nameof(model.EnrollmentId), "Select one of your active enrollments.");
        if (!ModelState.IsValid) return View(await BuildGameplayCreateModel(model));

        db.GameplaySubmissions.Add(new GameplaySubmission
        {
            EnrollmentId = model.EnrollmentId,
            VideoUrl = model.VideoUrl,
            Notes = model.Notes
        });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<StudentGameplayCreateViewModel> BuildGameplayCreateModel(StudentGameplayCreateViewModel model)
    {
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var enrollments = await db.Enrollments
            .Where(x => x.StudentId == User.UserId() && x.Status == EnrollmentStatus.Active)
            .Include(x => x.CoachingProgram)
            .OrderBy(x => x.CoachingProgram.Title.En)
            .ToListAsync();
        model.Enrollments = enrollments
            .Select(x => new SelectListItem(x.CoachingProgram.Title.Translate(culture), x.Id.ToString(), x.Id == model.EnrollmentId))
            .ToList();
        return model;
    }
}
