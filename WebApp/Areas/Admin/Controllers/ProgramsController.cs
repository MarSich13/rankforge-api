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
public class ProgramsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var programs = await db.CoachingPrograms
            .Include(x => x.Game)
            .Include(x => x.Coach)
            .Include(x => x.Lessons)
            .Include(x => x.Enrollments)
            .OrderBy(x => x.Game.Slug)
            .ThenBy(x => x.Title.En)
            .ToListAsync();

        return View(programs.Select(x => new AdminProgramListItemViewModel
        {
            Id = x.Id,
            Title = x.Title.Translate(culture),
            Game = x.Game.Name.Translate(culture),
            Coach = x.Coach.DisplayName,
            Level = DisplayText.For(x.Level),
            Price = x.Price,
            Lessons = x.Lessons.Count,
            Enrollments = x.Enrollments.Count
        }).ToList());
    }

    public async Task<IActionResult> Create()
    {
        return View("Form", await BuildFormModel(new AdminProgramFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminProgramFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", await BuildFormModel(model));

        db.CoachingPrograms.Add(new CoachingProgram
        {
            GameId = model.GameId,
            CoachId = model.CoachId,
            Description = model.Description,
            Level = model.Level,
            Price = model.Price,
            Title = { En = model.TitleEn, Et = model.TitleEt, Ru = model.TitleRu }
        });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var program = await db.CoachingPrograms.FindAsync(id);
        if (program is null) return NotFound();

        return View("Form", await BuildFormModel(new AdminProgramFormViewModel
        {
            Id = program.Id,
            TitleEn = program.Title.En,
            TitleEt = program.Title.Et,
            TitleRu = program.Title.Ru,
            Description = program.Description,
            Price = program.Price,
            Level = program.Level,
            GameId = program.GameId,
            CoachId = program.CoachId
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, AdminProgramFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View("Form", await BuildFormModel(model));

        var program = await db.CoachingPrograms.FindAsync(id);
        if (program is null) return NotFound();

        program.GameId = model.GameId;
        program.CoachId = model.CoachId;
        program.Description = model.Description;
        program.Level = model.Level;
        program.Price = model.Price;
        program.Title.En = model.TitleEn;
        program.Title.Et = model.TitleEt;
        program.Title.Ru = model.TitleRu;
        program.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var program = await db.CoachingPrograms
            .Include(x => x.Lessons)
            .Include(x => x.Enrollments)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (program is null) return NotFound();
        if (program.Lessons.Count > 0 || program.Enrollments.Count > 0)
        {
            TempData["AdminMessage"] = "Program has lessons or enrollments and cannot be deleted yet.";
            return RedirectToAction(nameof(Index));
        }

        db.CoachingPrograms.Remove(program);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<AdminProgramFormViewModel> BuildFormModel(AdminProgramFormViewModel model)
    {
        model.Games = await db.Games
            .OrderBy(x => x.Slug)
            .Select(x => new SelectListItem(x.Name.En, x.Id.ToString(), x.Id == model.GameId))
            .ToListAsync();
        model.Coaches = await db.AppUsers
            .Where(x => x.Role == AppRoles.Coach)
            .OrderBy(x => x.DisplayName)
            .Select(x => new SelectListItem($"{x.DisplayName} ({x.Email})", x.Id.ToString(), x.Id == model.CoachId))
            .ToListAsync();
        model.Levels = Enum.GetValues<CoachingLevel>()
            .Select(x => new SelectListItem(DisplayText.For(x), x.ToString(), x == model.Level))
            .ToList();
        return model;
    }
}
