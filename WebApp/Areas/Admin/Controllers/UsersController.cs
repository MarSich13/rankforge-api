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
public class UsersController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var users = await db.AppUsers
            .OrderBy(x => x.DisplayName)
            .Select(x => new AdminUserListItemViewModel
            {
                Id = x.Id,
                Email = x.Email,
                DisplayName = x.DisplayName,
                Role = x.Role,
                CurrentRank = x.CurrentRank
            })
            .ToListAsync();
        return View(users);
    }

    public IActionResult Create() => View("Form", BuildFormModel(new AdminUserFormViewModel()));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminUserFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", BuildFormModel(model));
        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Password is required for new users.");
            return View("Form", BuildFormModel(model));
        }
        if (await db.AppUsers.AnyAsync(x => x.Email == model.Email.ToLower()))
        {
            ModelState.AddModelError(nameof(model.Email), "Email is already registered.");
            return View("Form", BuildFormModel(model));
        }

        db.AppUsers.Add(new AppUser
        {
            Email = model.Email.ToLowerInvariant(),
            DisplayName = model.DisplayName,
            Role = NormalizeRole(model.Role),
            CurrentRank = model.CurrentRank,
            PasswordHash = PasswordHasher.Hash(model.Password)
        });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var user = await db.AppUsers.FindAsync(id);
        if (user is null) return NotFound();

        return View("Form", BuildFormModel(new AdminUserFormViewModel
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            Role = user.Role,
            CurrentRank = user.CurrentRank
        }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, AdminUserFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View("Form", BuildFormModel(model));

        var user = await db.AppUsers.FindAsync(id);
        if (user is null) return NotFound();
        if (await db.AppUsers.AnyAsync(x => x.Id != id && x.Email == model.Email.ToLower()))
        {
            ModelState.AddModelError(nameof(model.Email), "Email is already registered.");
            return View("Form", BuildFormModel(model));
        }

        user.Email = model.Email.ToLowerInvariant();
        user.DisplayName = model.DisplayName;
        user.Role = NormalizeRole(model.Role);
        user.CurrentRank = model.CurrentRank;
        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            user.PasswordHash = PasswordHasher.Hash(model.Password);
        }
        user.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var user = await db.AppUsers.FindAsync(id);
        if (user is null) return NotFound();

        var hasReferences = await db.CoachingPrograms.AnyAsync(x => x.CoachId == id)
                            || await db.Enrollments.AnyAsync(x => x.StudentId == id)
                            || await db.RankProgressEntries.AnyAsync(x => x.StudentId == id)
                            || await db.Conversations.AnyAsync(x => x.StudentId == id || x.CoachId == id)
                            || await db.Messages.AnyAsync(x => x.SenderId == id);
        if (hasReferences)
        {
            TempData["AdminMessage"] = "User has domain records attached and cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        db.AppUsers.Remove(user);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private static AdminUserFormViewModel BuildFormModel(AdminUserFormViewModel model)
    {
        model.Roles = new[]
        {
            AppRoles.Admin,
            AppRoles.Coach,
            AppRoles.Student
        }.Select(x => new SelectListItem(x, x, x == model.Role)).ToList();
        return model;
    }

    private static string NormalizeRole(string role) =>
        role is AppRoles.Admin or AppRoles.Coach or AppRoles.Student ? role : AppRoles.Student;
}
