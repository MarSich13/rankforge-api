using App.DAL.EF;
using App.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Extensions;
using WebApp.ViewModels;

namespace WebApp.Controllers;

public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return View(new HomeDashboardViewModel());
        }

        var userId = User.UserId();
        var user = await db.AppUsers.FindAsync(userId);
        var model = new HomeDashboardViewModel
        {
            DisplayName = user?.DisplayName ?? User.Identity.Name ?? string.Empty,
            Role = user?.Role ?? string.Empty,
            ActivePrograms = await db.Enrollments.CountAsync(x => x.StudentId == userId && x.Status == EnrollmentStatus.Active),
            OpenTasks = await db.TrainingTasks.CountAsync(x => x.Enrollment.StudentId == userId && x.Submissions.Count == 0),
            GameplayReviews = await db.GameplayReviews.CountAsync(x => x.GameplaySubmission.Enrollment.StudentId == userId),
            RecentMessages = await db.Messages
                .Where(x => x.Conversation.StudentId == userId || x.Conversation.CoachId == userId)
                .OrderByDescending(x => x.CreatedAtUtc)
                .Take(5)
                .Select(x => x.Body)
                .ToListAsync()
        };
        return View(model);
    }

    [Authorize]
    public IActionResult Privacy() => View();
}
