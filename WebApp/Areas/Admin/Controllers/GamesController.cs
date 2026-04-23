using App.DAL.EF;
using App.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.ViewModels;

namespace WebApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = AppRoles.Admin)]
public class GamesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var games = await db.Games.Include(x => x.CoachingPrograms)
            .OrderBy(x => x.Slug)
            .Select(x => new AdminGameViewModel
            {
                Id = x.Id,
                Slug = x.Slug,
                NameEn = x.Name.En,
                NameEt = x.Name.Et,
                ProgramCount = x.CoachingPrograms.Count
            })
            .ToListAsync();
        return View(games);
    }

    public IActionResult Create() => View(new AdminGameViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminGameViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        db.Games.Add(new Game { Slug = model.Slug, Name = { En = model.NameEn, Et = model.NameEt, Ru = model.NameEn } });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
