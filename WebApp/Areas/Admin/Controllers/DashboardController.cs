using App.DAL.EF;
using App.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.ViewModels;

namespace WebApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = AppRoles.Admin)]
public class DashboardController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(new AdminDashboardViewModel
        {
            Users = await db.AppUsers.CountAsync(),
            Games = await db.Games.CountAsync(),
            Programs = await db.CoachingPrograms.CountAsync(),
            ActiveEnrollments = await db.Enrollments.CountAsync(x => x.Status == EnrollmentStatus.Active)
        });
    }
}
