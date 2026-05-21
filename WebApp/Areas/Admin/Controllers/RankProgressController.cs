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
public class RankProgressController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var rows = await db.RankProgressEntries
            .Include(x => x.Student)
            .Include(x => x.Game)
            .OrderByDescending(x => x.RecordedOn)
            .ToListAsync();

        return View(rows.Select(x => new AdminRankProgressListItemViewModel
        {
            Id = x.Id,
            Student = x.Student.DisplayName,
            Game = x.Game.Name.Translate(culture),
            RankName = x.RankName,
            Rating = x.Rating,
            RecordedOn = x.RecordedOn
        }).ToList());
    }

    public async Task<IActionResult> Create() =>
        View("Form", await BuildFormModel(new AdminRankProgressFormViewModel()));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminRankProgressFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", await BuildFormModel(model));

        db.RankProgressEntries.Add(new RankProgress
        {
            StudentId = model.StudentId,
            GameId = model.GameId,
            RankName = model.RankName,
            Rating = model.Rating,
            RecordedOn = model.RecordedOn
        });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var progress = await db.RankProgressEntries.FindAsync(id);
        if (progress is null) return NotFound();

        return View("Form", await BuildFormModel(new AdminRankProgressFormViewModel
        {
            Id = progress.Id,
            StudentId = progress.StudentId,
            GameId = progress.GameId,
            RankName = progress.RankName,
            Rating = progress.Rating,
            RecordedOn = progress.RecordedOn
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, AdminRankProgressFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View("Form", await BuildFormModel(model));

        var progress = await db.RankProgressEntries.FindAsync(id);
        if (progress is null) return NotFound();

        progress.StudentId = model.StudentId;
        progress.GameId = model.GameId;
        progress.RankName = model.RankName;
        progress.Rating = model.Rating;
        progress.RecordedOn = model.RecordedOn;
        progress.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var progress = await db.RankProgressEntries.FindAsync(id);
        if (progress is null) return NotFound();

        db.RankProgressEntries.Remove(progress);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<AdminRankProgressFormViewModel> BuildFormModel(AdminRankProgressFormViewModel model)
    {
        model.Students = await db.AppUsers
            .Where(x => x.Role == AppRoles.Student)
            .OrderBy(x => x.DisplayName)
            .Select(x => new SelectListItem($"{x.DisplayName} ({x.Email})", x.Id.ToString(), x.Id == model.StudentId))
            .ToListAsync();
        model.Games = await db.Games
            .OrderBy(x => x.Name.En)
            .Select(x => new SelectListItem(x.Name.En, x.Id.ToString(), x.Id == model.GameId))
            .ToListAsync();
        return model;
    }
}
