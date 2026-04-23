using App.DAL.EF;
using App.DTO.v1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Extensions;

namespace WebApp.Controllers;

[Authorize]
public class CoachingController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var userId = User.UserId();
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var taskRows = await db.TrainingTasks
            .Where(x => x.Enrollment.StudentId == userId)
            .Include(x => x.Enrollment).ThenInclude(x => x.CoachingProgram)
            .Include(x => x.Submissions)
            .OrderBy(x => x.DueAtUtc)
            .ToListAsync();

        var tasks = taskRows
            .Select(x => new TrainingTaskDto(x.Id, x.EnrollmentId, x.Title.Translate(culture), x.Instructions, x.DueAtUtc, x.Submissions.Count))
            .ToList();

        return View(tasks);
    }
}
