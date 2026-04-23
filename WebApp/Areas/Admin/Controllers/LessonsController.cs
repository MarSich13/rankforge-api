using App.DAL.EF;
using App.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApp.ViewModels;

namespace WebApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = AppRoles.Admin)]
public class LessonsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(Guid? programId)
    {
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var query = db.Lessons.Include(x => x.CoachingProgram).AsQueryable();
        if (programId.HasValue) query = query.Where(x => x.CoachingProgramId == programId.Value);
        var lessons = await query.OrderByDescending(x => x.ScheduledAtUtc).ThenBy(x => x.Title.En).ToListAsync();

        return View(lessons.Select(x => new AdminLessonListItemViewModel
        {
            Id = x.Id,
            ProgramId = x.CoachingProgramId,
            Title = x.Title.Translate(culture),
            Program = x.CoachingProgram.Title.Translate(culture),
            ScheduledAtUtc = x.ScheduledAtUtc
        }).ToList());
    }

    public async Task<IActionResult> Create(Guid? programId)
    {
        return View("Form", await BuildFormModel(new AdminLessonFormViewModel
        {
            CoachingProgramId = programId ?? Guid.Empty
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminLessonFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", await BuildFormModel(model));

        db.Lessons.Add(new Lesson
        {
            CoachingProgramId = model.CoachingProgramId,
            Content = model.Content,
            ScheduledAtUtc = model.ScheduledAtUtc,
            Title = { En = model.TitleEn, Et = model.TitleEt, Ru = model.TitleRu }
        });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { programId = model.CoachingProgramId });
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var lesson = await db.Lessons.FindAsync(id);
        if (lesson is null) return NotFound();

        return View("Form", await BuildFormModel(new AdminLessonFormViewModel
        {
            Id = lesson.Id,
            CoachingProgramId = lesson.CoachingProgramId,
            TitleEn = lesson.Title.En,
            TitleEt = lesson.Title.Et,
            TitleRu = lesson.Title.Ru,
            Content = lesson.Content,
            ScheduledAtUtc = lesson.ScheduledAtUtc
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, AdminLessonFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View("Form", await BuildFormModel(model));

        var lesson = await db.Lessons.FindAsync(id);
        if (lesson is null) return NotFound();

        lesson.CoachingProgramId = model.CoachingProgramId;
        lesson.Content = model.Content;
        lesson.ScheduledAtUtc = model.ScheduledAtUtc;
        lesson.Title.En = model.TitleEn;
        lesson.Title.Et = model.TitleEt;
        lesson.Title.Ru = model.TitleRu;
        lesson.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { programId = model.CoachingProgramId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var lesson = await db.Lessons.FindAsync(id);
        if (lesson is null) return NotFound();
        var programId = lesson.CoachingProgramId;
        db.Lessons.Remove(lesson);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { programId });
    }

    private async Task<AdminLessonFormViewModel> BuildFormModel(AdminLessonFormViewModel model)
    {
        model.Programs = await db.CoachingPrograms
            .OrderBy(x => x.Title.En)
            .Select(x => new SelectListItem(x.Title.En, x.Id.ToString(), x.Id == model.CoachingProgramId))
            .ToListAsync();
        return model;
    }
}
