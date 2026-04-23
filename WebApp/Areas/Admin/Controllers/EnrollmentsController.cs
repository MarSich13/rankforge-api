using App.DAL.EF;
using App.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApp.Helpers;
using WebApp.ViewModels;

namespace WebApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = AppRoles.Admin)]
public class EnrollmentsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, Guid? studentId, Guid? programId, EnrollmentStatus? status)
    {
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var query = db.Enrollments
            .Include(x => x.Student)
            .Include(x => x.CoachingProgram).ThenInclude(x => x.Coach)
            .AsQueryable();
        var totalCount = await query.CountAsync();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalized = search.Trim().ToLower();
            query = query.Where(x =>
                x.Student.DisplayName.ToLower().Contains(normalized) ||
                x.Student.Email.ToLower().Contains(normalized) ||
                x.CoachingProgram.Title.En.ToLower().Contains(normalized) ||
                x.CoachingProgram.Coach.DisplayName.ToLower().Contains(normalized));
        }

        if (studentId.HasValue) query = query.Where(x => x.StudentId == studentId.Value);
        if (programId.HasValue) query = query.Where(x => x.CoachingProgramId == programId.Value);
        if (status.HasValue) query = query.Where(x => x.Status == status.Value);

        var enrollments = await query
            .OrderBy(x => x.Student.DisplayName)
            .ThenBy(x => x.CoachingProgram.Title.En)
            .ToListAsync();

        var model = new AdminEnrollmentIndexViewModel
        {
            Search = search,
            StudentId = studentId,
            ProgramId = programId,
            Status = status,
            TotalCount = totalCount,
            FilteredCount = enrollments.Count,
            Items = enrollments.Select(x => new AdminEnrollmentListItemViewModel
            {
                Id = x.Id,
                Student = $"{x.Student.DisplayName} ({x.Student.Email})",
                Program = x.CoachingProgram.Title.Translate(culture),
                Coach = x.CoachingProgram.Coach.DisplayName,
                Status = DisplayText.For(x.Status)
            }).ToList(),
            Students = await BuildStudentOptions(studentId),
            Programs = await BuildProgramOptions(programId),
            Statuses = BuildStatusOptions(status)
        };

        return View(model);
    }

    public async Task<IActionResult> Create()
    {
        return View("Form", await BuildFormModel(new AdminEnrollmentFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminEnrollmentFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", await BuildFormModel(model));

        var exists = await db.Enrollments.AnyAsync(x =>
            x.StudentId == model.StudentId && x.CoachingProgramId == model.CoachingProgramId);
        if (exists)
        {
            ModelState.AddModelError(string.Empty, "This student is already enrolled in the selected program.");
            return View("Form", await BuildFormModel(model));
        }

        db.Enrollments.Add(new Enrollment
        {
            StudentId = model.StudentId,
            CoachingProgramId = model.CoachingProgramId,
            Status = model.Status
        });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var enrollment = await db.Enrollments.FindAsync(id);
        if (enrollment is null) return NotFound();

        return View("Form", await BuildFormModel(new AdminEnrollmentFormViewModel
        {
            Id = enrollment.Id,
            StudentId = enrollment.StudentId,
            CoachingProgramId = enrollment.CoachingProgramId,
            Status = enrollment.Status
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, AdminEnrollmentFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View("Form", await BuildFormModel(model));

        var enrollment = await db.Enrollments.FindAsync(id);
        if (enrollment is null) return NotFound();

        enrollment.StudentId = model.StudentId;
        enrollment.CoachingProgramId = model.CoachingProgramId;
        enrollment.Status = model.Status;
        enrollment.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var enrollment = await db.Enrollments.FindAsync(id);
        if (enrollment is null) return NotFound();
        var hasWork = await db.TrainingTasks.AnyAsync(x => x.EnrollmentId == id)
                      || await db.GameplaySubmissions.AnyAsync(x => x.EnrollmentId == id);
        if (hasWork)
        {
            TempData["AdminMessage"] = "Enrollment has student work attached and cannot be deleted. Change its status instead.";
            return RedirectToAction(nameof(Index));
        }

        db.Enrollments.Remove(enrollment);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<AdminEnrollmentFormViewModel> BuildFormModel(AdminEnrollmentFormViewModel model)
    {
        model.Students = await BuildStudentOptions(model.StudentId, includeAllOption: false);
        model.Programs = await BuildProgramOptions(model.CoachingProgramId, includeAllOption: false);
        model.Statuses = BuildStatusOptions(model.Status, includeAllOption: false);
        return model;
    }

    private async Task<IReadOnlyList<SelectListItem>> BuildStudentOptions(Guid? selectedId, bool includeAllOption = true)
    {
        var options = await db.AppUsers
            .Where(x => x.Role == AppRoles.Student)
            .OrderBy(x => x.DisplayName)
            .Select(x => new SelectListItem($"{x.DisplayName} ({x.Email})", x.Id.ToString(), x.Id == selectedId))
            .ToListAsync();
        if (includeAllOption) options.Insert(0, new SelectListItem("All students", string.Empty, selectedId is null));
        return options;
    }

    private async Task<IReadOnlyList<SelectListItem>> BuildProgramOptions(Guid? selectedId, bool includeAllOption = true)
    {
        var options = await db.CoachingPrograms
            .OrderBy(x => x.Title.En)
            .Select(x => new SelectListItem(x.Title.En, x.Id.ToString(), x.Id == selectedId))
            .ToListAsync();
        if (includeAllOption) options.Insert(0, new SelectListItem("All programs", string.Empty, selectedId is null));
        return options;
    }

    private static IReadOnlyList<SelectListItem> BuildStatusOptions(EnrollmentStatus? selectedStatus, bool includeAllOption = true)
    {
        var options = Enum.GetValues<EnrollmentStatus>()
            .Select(x => new SelectListItem(DisplayText.For(x), x.ToString(), x == selectedStatus))
            .ToList();
        if (includeAllOption) options.Insert(0, new SelectListItem(Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName == "et" ? "Kõik staatused" : "All statuses", string.Empty, selectedStatus is null));
        return options;
    }
}
