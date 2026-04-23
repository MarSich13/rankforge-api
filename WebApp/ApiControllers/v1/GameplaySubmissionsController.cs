using Asp.Versioning;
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
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName)]
public class GameplaySubmissionsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GameplaySubmissionDto>>> GetAll()
    {
        var userId = User.UserId();
        var query = db.GameplaySubmissions.Include(x => x.Enrollment).Include(x => x.Review).AsQueryable();
        if (User.IsInRole(AppRoles.Coach))
        {
            query = query.Where(x => x.Enrollment.CoachingProgram.CoachId == userId);
        }
        else if (!User.IsInRole(AppRoles.Admin))
        {
            query = query.Where(x => x.Enrollment.StudentId == userId);
        }

        return await query.Select(x => new GameplaySubmissionDto(x.Id, x.EnrollmentId, x.VideoUrl, x.Notes, x.Status.ToString(), x.Review == null ? null : x.Review.Feedback)).ToListAsync();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GameplaySubmissionDto>> Get(Guid id)
    {
        var submission = await db.GameplaySubmissions.Include(x => x.Enrollment).Include(x => x.Review).FirstOrDefaultAsync(x => x.Id == id);
        if (submission is null) return NotFound();
        if (!await CanReadSubmission(submission)) return Forbid();

        return new GameplaySubmissionDto(submission.Id, submission.EnrollmentId, submission.VideoUrl, submission.Notes, submission.Status.ToString(), submission.Review?.Feedback);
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

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<GameplaySubmissionDto>> Update(Guid id, GameplaySubmissionUpdateDto dto)
    {
        var submission = await db.GameplaySubmissions.Include(x => x.Enrollment).Include(x => x.Review).FirstOrDefaultAsync(x => x.Id == id);
        if (submission is null) return NotFound();
        if (!await CanEditSubmission(submission)) return Forbid();

        var enrollment = await db.Enrollments.FirstOrDefaultAsync(x => x.Id == dto.EnrollmentId);
        if (enrollment is null) return NotFound("Enrollment not found.");
        if (!User.IsInRole(AppRoles.Admin) && enrollment.StudentId != User.UserId()) return Forbid();

        submission.EnrollmentId = dto.EnrollmentId;
        submission.VideoUrl = dto.VideoUrl;
        submission.Notes = dto.Notes;
        submission.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Ok(new GameplaySubmissionDto(submission.Id, submission.EnrollmentId, submission.VideoUrl, submission.Notes, submission.Status.ToString(), submission.Review?.Feedback));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var submission = await db.GameplaySubmissions.Include(x => x.Review).FirstOrDefaultAsync(x => x.Id == id);
        if (submission is null) return NotFound();
        if (!await CanEditSubmission(submission)) return Forbid();

        if (submission.Review is not null)
        {
            db.GameplayReviews.Remove(submission.Review);
        }

        db.GameplaySubmissions.Remove(submission);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<bool> CanReadSubmission(GameplaySubmission submission)
    {
        if (User.IsInRole(AppRoles.Admin)) return true;
        var userId = User.UserId();
        if (User.IsInRole(AppRoles.Coach))
        {
            return await db.Enrollments.AnyAsync(x => x.Id == submission.EnrollmentId && x.CoachingProgram.CoachId == userId);
        }

        return submission.Enrollment.StudentId == userId;
    }

    private async Task<bool> CanEditSubmission(GameplaySubmission submission)
    {
        if (User.IsInRole(AppRoles.Admin)) return true;
        if (User.IsInRole(AppRoles.Coach)) return false;

        var userId = User.UserId();
        return await db.Enrollments.AnyAsync(x => x.Id == submission.EnrollmentId && x.StudentId == userId);
    }
}
