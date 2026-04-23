using App.DAL.EF;
using App.Domain;
using App.DTO.v1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Extensions;
using WebApp.Services;

namespace WebApp.ApiControllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName)]
public class GameplaySubmissionsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GameplaySubmissionDto>>> Get()
    {
        var userId = User.UserId();
        var query = db.GameplaySubmissions.Include(x => x.Enrollment).Include(x => x.Review).AsQueryable();
        if (!User.IsInRole(AppRoles.Admin) && !User.IsInRole(AppRoles.Coach))
        {
            query = query.Where(x => x.Enrollment.StudentId == userId);
        }

        return await query.Select(x => new GameplaySubmissionDto(x.Id, x.EnrollmentId, x.VideoUrl, x.Notes, x.Status.ToString(), x.Review == null ? null : x.Review.Feedback)).ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<GameplaySubmissionDto>> Create(GameplaySubmissionCreateDto dto)
    {
        var userId = User.UserId();
        var enrollment = await db.Enrollments.FirstOrDefaultAsync(x => x.Id == dto.EnrollmentId);
        if (enrollment is null) return NotFound("Enrollment not found.");
        if (!User.IsInRole(AppRoles.Admin) && enrollment.StudentId != userId) return Forbid();

        var submission = new GameplaySubmission { EnrollmentId = dto.EnrollmentId, VideoUrl = dto.VideoUrl, Notes = dto.Notes };
        db.GameplaySubmissions.Add(submission);
        await db.SaveChangesAsync();
        return new GameplaySubmissionDto(submission.Id, submission.EnrollmentId, submission.VideoUrl, submission.Notes, submission.Status.ToString(), null);
    }
}
