using Asp.Versioning;
using App.DAL.EF;
using App.Domain;
using App.DTO.v1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Services;

namespace WebApp.ApiControllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName)]
public class LessonsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<LessonDto>>> GetAll(Guid? coachingProgramId = null)
    {
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var query = db.Lessons
            .AsNoTracking()
            .Include(x => x.CoachingProgram)
            .AsQueryable();
        if (coachingProgramId.HasValue) query = query.Where(x => x.CoachingProgramId == coachingProgramId.Value);

        var lessons = await query
            .OrderByDescending(x => x.ScheduledAtUtc)
            .ToListAsync();

        return lessons
            .Select(x => new LessonDto(x.Id, x.CoachingProgramId, x.CoachingProgram.Title.Translate(culture), x.Title.Translate(culture), x.Content, x.ScheduledAtUtc))
            .ToList();
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<LessonEditDto>> Get(Guid id)
    {
        var lesson = await db.Lessons.Include(x => x.CoachingProgram).FirstOrDefaultAsync(x => x.Id == id);
        if (lesson is null) return NotFound();

        return new LessonEditDto(lesson.Id, lesson.CoachingProgramId, new LangStrDto(lesson.Title.En, lesson.Title.Et, lesson.Title.Ru), lesson.Content, lesson.ScheduledAtUtc);
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<LessonDto>> Create(LessonCreateDto dto)
    {
        var lesson = new Lesson
        {
            CoachingProgramId = dto.CoachingProgramId,
            Content = dto.Content,
            ScheduledAtUtc = dto.ScheduledAtUtc,
            Title = { En = dto.Title.En, Et = dto.Title.Et, Ru = dto.Title.Ru }
        };
        db.Lessons.Add(lesson);
        await db.SaveChangesAsync();

        var program = await db.CoachingPrograms.FirstAsync(x => x.Id == lesson.CoachingProgramId);
        return CreatedAtAction(nameof(Get), new { id = lesson.Id }, new LessonEditDto(lesson.Id, lesson.CoachingProgramId, new LangStrDto(lesson.Title.En, lesson.Title.Et, lesson.Title.Ru), lesson.Content, lesson.ScheduledAtUtc));
    }

    [HttpPut("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<LessonDto>> Update(Guid id, LessonUpdateDto dto)
    {
        var lesson = await db.Lessons.Include(x => x.CoachingProgram).FirstOrDefaultAsync(x => x.Id == id);
        if (lesson is null) return NotFound();

        lesson.CoachingProgramId = dto.CoachingProgramId;
        lesson.Content = dto.Content;
        lesson.ScheduledAtUtc = dto.ScheduledAtUtc;
        lesson.Title.En = dto.Title.En;
        lesson.Title.Et = dto.Title.Et;
        lesson.Title.Ru = dto.Title.Ru;
        lesson.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        await db.Entry(lesson).Reference(x => x.CoachingProgram).LoadAsync();
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        return Ok(new LessonDto(lesson.Id, lesson.CoachingProgramId, lesson.CoachingProgram.Title.Translate(culture), lesson.Title.Translate(culture), lesson.Content, lesson.ScheduledAtUtc));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var lesson = await db.Lessons.FirstOrDefaultAsync(x => x.Id == id);
        if (lesson is null) return NotFound();

        db.Lessons.Remove(lesson);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
