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

[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Coach}")]
public class CoachController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Submissions(SubmissionStatus? status, string? search)
    {
        var userId = User.UserId();
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var query = CoachScopedSubmissions(userId);
        var totalCount = await query.CountAsync();

        if (status.HasValue) query = query.Where(x => x.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalized = search.Trim().ToLower();
            query = query.Where(x =>
                x.Enrollment.Student.DisplayName.ToLower().Contains(normalized) ||
                x.Enrollment.Student.Email.ToLower().Contains(normalized) ||
                x.Enrollment.CoachingProgram.Title.En.ToLower().Contains(normalized) ||
                x.Notes.ToLower().Contains(normalized));
        }

        var submissions = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync();

        return View(new CoachSubmissionsIndexViewModel
        {
            Status = status,
            Search = search,
            TotalCount = totalCount,
            FilteredCount = submissions.Count,
            Statuses = BuildSubmissionStatusOptions(status),
            Items = submissions.Select(x => new CoachSubmissionListItemViewModel
            {
                Id = x.Id,
                Student = $"{x.Enrollment.Student.DisplayName} ({x.Enrollment.Student.Email})",
                Program = x.Enrollment.CoachingProgram.Title.Translate(culture),
                VideoUrl = x.VideoUrl,
                Notes = x.Notes,
                Status = DisplayText.For(x.Status),
                Feedback = x.Review?.Feedback,
                CreatedAtUtc = x.CreatedAtUtc
            }).ToList()
        });
    }

    public async Task<IActionResult> Review(Guid id)
    {
        var submission = await CoachScopedSubmissions(User.UserId()).FirstOrDefaultAsync(x => x.Id == id);
        if (submission is null) return NotFound();
        var culture = Thread.CurrentThread.CurrentUICulture.Name;

        return View(await BuildReviewModel(new CoachReviewFormViewModel
        {
            SubmissionId = submission.Id,
            Student = $"{submission.Enrollment.Student.DisplayName} ({submission.Enrollment.Student.Email})",
            Program = submission.Enrollment.CoachingProgram.Title.Translate(culture),
            VideoUrl = submission.VideoUrl,
            Notes = submission.Notes,
            Feedback = submission.Review?.Feedback ?? string.Empty,
            ReviewVideoUrl = submission.Review?.ReviewVideoUrl,
            Status = submission.Status == SubmissionStatus.Submitted ? SubmissionStatus.Reviewed : submission.Status
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(Guid id, CoachReviewFormViewModel model)
    {
        if (id != model.SubmissionId) return BadRequest();
        var submission = await CoachScopedSubmissions(User.UserId()).FirstOrDefaultAsync(x => x.Id == id);
        if (submission is null) return NotFound();
        if (!ModelState.IsValid)
        {
            model.Student = $"{submission.Enrollment.Student.DisplayName} ({submission.Enrollment.Student.Email})";
            model.Program = submission.Enrollment.CoachingProgram.Title.Translate(Thread.CurrentThread.CurrentUICulture.Name);
            model.VideoUrl = submission.VideoUrl;
            model.Notes = submission.Notes;
            return View(await BuildReviewModel(model));
        }

        submission.Status = model.Status;
        submission.UpdatedAtUtc = DateTime.UtcNow;
        if (submission.Review is null)
        {
            db.GameplayReviews.Add(new GameplayReview
            {
                GameplaySubmissionId = submission.Id,
                CoachId = User.UserId(),
                Feedback = model.Feedback,
                ReviewVideoUrl = model.ReviewVideoUrl
            });
        }
        else
        {
            submission.Review.Feedback = model.Feedback;
            submission.Review.ReviewVideoUrl = model.ReviewVideoUrl;
            submission.Review.UpdatedAtUtc = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Submissions));
    }

    public async Task<IActionResult> Tasks()
    {
        var userId = User.UserId();
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var query = db.TrainingTasks
            .Include(x => x.Enrollment).ThenInclude(x => x.Student)
            .Include(x => x.Enrollment).ThenInclude(x => x.CoachingProgram)
            .Include(x => x.Submissions)
            .AsQueryable();
        if (!User.IsInRole(AppRoles.Admin))
        {
            query = query.Where(x => x.Enrollment.CoachingProgram.CoachId == userId);
        }

        var tasks = await query.OrderBy(x => x.DueAtUtc).ToListAsync();
        return View(new CoachTasksIndexViewModel
        {
            Items = tasks.Select(x => new CoachTaskListItemViewModel
            {
                Id = x.Id,
                Student = $"{x.Enrollment.Student.DisplayName} ({x.Enrollment.Student.Email})",
                Program = x.Enrollment.CoachingProgram.Title.Translate(culture),
                Title = x.Title.Translate(culture),
                DueAtUtc = x.DueAtUtc,
                Submissions = x.Submissions.Count,
                SubmissionItems = x.Submissions
                    .OrderByDescending(s => s.CreatedAtUtc)
                    .Select(s => new CoachTaskSubmissionViewModel
                    {
                        Id = s.Id,
                        TaskTitle = x.Title.Translate(culture),
                        Student = $"{x.Enrollment.Student.DisplayName} ({x.Enrollment.Student.Email})",
                        Notes = s.Notes,
                        Status = DisplayText.For(s.Status),
                        CoachFeedback = s.CoachFeedback,
                        CreatedAtUtc = s.CreatedAtUtc
                    })
                    .ToList()
            }).ToList()
        });
    }

    public async Task<IActionResult> CreateTask(Guid? enrollmentId)
    {
        return View("TaskForm", await BuildTaskModel(new CoachTaskFormViewModel
        {
            EnrollmentId = enrollmentId ?? Guid.Empty
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTask(CoachTaskFormViewModel model)
    {
        if (!await CanAccessEnrollment(model.EnrollmentId)) return Forbid();
        if (!ModelState.IsValid) return View("TaskForm", await BuildTaskModel(model));

        db.TrainingTasks.Add(new TrainingTask
        {
            EnrollmentId = model.EnrollmentId,
            Instructions = model.Instructions,
            DueAtUtc = model.DueAtUtc,
            Title = { En = model.TitleEn, Et = model.TitleEt, Ru = model.TitleRu }
        });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Tasks));
    }

    public async Task<IActionResult> Progress()
    {
        var userId = User.UserId();
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var query = db.RankProgressEntries
            .Include(x => x.Student)
            .Include(x => x.Game)
            .AsQueryable();
        if (!User.IsInRole(AppRoles.Admin))
        {
            query = query.Where(x => db.Enrollments.Any(e =>
                e.StudentId == x.StudentId &&
                e.CoachingProgram.GameId == x.GameId &&
                e.CoachingProgram.CoachId == userId));
        }

        var entries = await query.OrderByDescending(x => x.RecordedOn).ToListAsync();
        return View(new CoachRankProgressIndexViewModel
        {
            Items = entries.Select(x => new CoachRankProgressItemViewModel
            {
                Student = $"{x.Student.DisplayName} ({x.Student.Email})",
                Game = x.Game.Name.Translate(culture),
                RankName = x.RankName,
                Rating = x.Rating,
                RecordedOn = x.RecordedOn
            }).ToList()
        });
    }

    public async Task<IActionResult> AddProgress(Guid? enrollmentId)
    {
        string studentGameKey = string.Empty;
        if (enrollmentId.HasValue)
        {
            var enrollment = await db.Enrollments
                .Include(x => x.CoachingProgram)
                .FirstOrDefaultAsync(x => x.Id == enrollmentId.Value);
            if (enrollment is not null)
            {
                studentGameKey = BuildStudentGameKey(enrollment.StudentId, enrollment.CoachingProgram.GameId);
            }
        }

        return View("ProgressForm", await BuildProgressModel(new CoachRankProgressFormViewModel
        {
            StudentGameKey = studentGameKey
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddProgress(CoachRankProgressFormViewModel model)
    {
        if (!TryParseStudentGameKey(model.StudentGameKey, out var studentId, out var gameId))
        {
            ModelState.AddModelError(nameof(model.StudentGameKey), "Select a student and game.");
        }
        else if (!await CanAccessStudentGame(studentId, gameId))
        {
            return Forbid();
        }

        if (!ModelState.IsValid) return View("ProgressForm", await BuildProgressModel(model));

        db.RankProgressEntries.Add(new RankProgress
        {
            StudentId = studentId,
            GameId = gameId,
            RankName = model.RankName,
            Rating = model.Rating,
            RecordedOn = model.RecordedOn
        });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Progress));
    }

    public async Task<IActionResult> ReviewTaskSubmission(Guid id)
    {
        var submission = await CoachScopedTaskSubmissions(User.UserId()).FirstOrDefaultAsync(x => x.Id == id);
        if (submission is null) return NotFound();
        var culture = Thread.CurrentThread.CurrentUICulture.Name;

        return View(await BuildTaskSubmissionReviewModel(new CoachTaskSubmissionReviewViewModel
        {
            SubmissionId = submission.Id,
            Student = $"{submission.TrainingTask.Enrollment.Student.DisplayName} ({submission.TrainingTask.Enrollment.Student.Email})",
            TaskTitle = submission.TrainingTask.Title.Translate(culture),
            StudentNotes = submission.Notes,
            SubmittedAtUtc = submission.CreatedAtUtc,
            Status = submission.Status == SubmissionStatus.Submitted ? SubmissionStatus.Reviewed : submission.Status,
            CoachFeedback = submission.CoachFeedback ?? string.Empty
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewTaskSubmission(Guid id, CoachTaskSubmissionReviewViewModel model)
    {
        if (id != model.SubmissionId) return BadRequest();
        var submission = await CoachScopedTaskSubmissions(User.UserId()).FirstOrDefaultAsync(x => x.Id == id);
        if (submission is null) return NotFound();
        if (!ModelState.IsValid)
        {
            var culture = Thread.CurrentThread.CurrentUICulture.Name;
            model.Student = $"{submission.TrainingTask.Enrollment.Student.DisplayName} ({submission.TrainingTask.Enrollment.Student.Email})";
            model.TaskTitle = submission.TrainingTask.Title.Translate(culture);
            model.StudentNotes = submission.Notes;
            model.SubmittedAtUtc = submission.CreatedAtUtc;
            return View(await BuildTaskSubmissionReviewModel(model));
        }

        submission.Status = model.Status;
        submission.CoachFeedback = model.CoachFeedback;
        submission.ReviewedByCoachId = User.UserId();
        submission.ReviewedAtUtc = DateTime.UtcNow;
        submission.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Tasks));
    }

    private IQueryable<GameplaySubmission> CoachScopedSubmissions(Guid userId)
    {
        var query = db.GameplaySubmissions
            .Include(x => x.Enrollment).ThenInclude(x => x.Student)
            .Include(x => x.Enrollment).ThenInclude(x => x.CoachingProgram)
            .Include(x => x.Review)
            .AsQueryable();
        return User.IsInRole(AppRoles.Admin)
            ? query
            : query.Where(x => x.Enrollment.CoachingProgram.CoachId == userId);
    }

    private async Task<bool> CanAccessEnrollment(Guid enrollmentId)
    {
        if (User.IsInRole(AppRoles.Admin)) return true;
        var userId = User.UserId();
        return await db.Enrollments.AnyAsync(x => x.Id == enrollmentId && x.CoachingProgram.CoachId == userId);
    }

    private IQueryable<TaskSubmission> CoachScopedTaskSubmissions(Guid userId)
    {
        var query = db.TaskSubmissions
            .Include(x => x.TrainingTask).ThenInclude(x => x.Enrollment).ThenInclude(x => x.Student)
            .Include(x => x.TrainingTask).ThenInclude(x => x.Enrollment).ThenInclude(x => x.CoachingProgram)
            .AsQueryable();
        return User.IsInRole(AppRoles.Admin)
            ? query
            : query.Where(x => x.TrainingTask.Enrollment.CoachingProgram.CoachId == userId);
    }

    private async Task<CoachTaskFormViewModel> BuildTaskModel(CoachTaskFormViewModel model)
    {
        var userId = User.UserId();
        var query = db.Enrollments
            .Include(x => x.Student)
            .Include(x => x.CoachingProgram)
            .Where(x => x.Status == EnrollmentStatus.Active)
            .AsQueryable();
        if (!User.IsInRole(AppRoles.Admin))
        {
            query = query.Where(x => x.CoachingProgram.CoachId == userId);
        }

        model.Enrollments = await query
            .OrderBy(x => x.Student.DisplayName)
            .Select(x => new SelectListItem(
                $"{x.Student.DisplayName} - {x.CoachingProgram.Title.En}",
                x.Id.ToString(),
                x.Id == model.EnrollmentId))
            .ToListAsync();
        return model;
    }

    private async Task<CoachRankProgressFormViewModel> BuildProgressModel(CoachRankProgressFormViewModel model)
    {
        var userId = User.UserId();
        var query = db.Enrollments
            .Include(x => x.Student)
            .Include(x => x.CoachingProgram).ThenInclude(x => x.Game)
            .Where(x => x.Status == EnrollmentStatus.Active)
            .AsQueryable();
        if (!User.IsInRole(AppRoles.Admin))
        {
            query = query.Where(x => x.CoachingProgram.CoachId == userId);
        }

        var rows = await query
            .OrderBy(x => x.Student.DisplayName)
            .ThenBy(x => x.CoachingProgram.Game.Name.En)
            .ToListAsync();

        model.StudentGames = rows
            .GroupBy(x => new { x.StudentId, x.CoachingProgram.GameId })
            .Select(g => g.First())
            .Select(x =>
            {
                var key = BuildStudentGameKey(x.StudentId, x.CoachingProgram.GameId);
                return new SelectListItem(
                    $"{x.Student.DisplayName} - {x.CoachingProgram.Game.Name.En}",
                    key,
                    key == model.StudentGameKey);
            })
            .ToList();
        return model;
    }

    private async Task<bool> CanAccessStudentGame(Guid studentId, Guid gameId)
    {
        if (User.IsInRole(AppRoles.Admin))
        {
            return await db.Enrollments.AnyAsync(x =>
                x.StudentId == studentId &&
                x.CoachingProgram.GameId == gameId &&
                x.Status == EnrollmentStatus.Active);
        }

        var userId = User.UserId();
        return await db.Enrollments.AnyAsync(x =>
            x.StudentId == studentId &&
            x.CoachingProgram.GameId == gameId &&
            x.CoachingProgram.CoachId == userId &&
            x.Status == EnrollmentStatus.Active);
    }

    private static string BuildStudentGameKey(Guid studentId, Guid gameId)
    {
        return $"{studentId:N}:{gameId:N}";
    }

    private static bool TryParseStudentGameKey(string value, out Guid studentId, out Guid gameId)
    {
        studentId = Guid.Empty;
        gameId = Guid.Empty;
        var parts = value.Split(':', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        return parts.Length == 2 && Guid.TryParse(parts[0], out studentId) && Guid.TryParse(parts[1], out gameId);
    }

    private static Task<CoachReviewFormViewModel> BuildReviewModel(CoachReviewFormViewModel model)
    {
        model.Statuses = BuildSubmissionStatusOptions(model.Status, includeAllOption: false);
        return Task.FromResult(model);
    }

    private static Task<CoachTaskSubmissionReviewViewModel> BuildTaskSubmissionReviewModel(CoachTaskSubmissionReviewViewModel model)
    {
        model.Statuses = BuildSubmissionStatusOptions(model.Status, includeAllOption: false);
        return Task.FromResult(model);
    }

    private static IReadOnlyList<SelectListItem> BuildSubmissionStatusOptions(SubmissionStatus? selected, bool includeAllOption = true)
    {
        var options = Enum.GetValues<SubmissionStatus>()
            .Select(x => new SelectListItem(DisplayText.For(x), x.ToString(), x == selected))
            .ToList();
        if (includeAllOption) options.Insert(0, new SelectListItem(Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName == "et" ? "Kõik staatused" : "All statuses", string.Empty, selected is null));
        return options;
    }
}
