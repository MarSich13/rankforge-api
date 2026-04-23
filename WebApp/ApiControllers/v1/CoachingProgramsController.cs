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
public class CoachingProgramsController(AppDbContext db) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<CoachingProgramEditDto>> Get(Guid id)
    {
        var program = await db.CoachingPrograms.Include(x => x.Game).Include(x => x.Coach)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (program is null) return NotFound();

        return new CoachingProgramEditDto(program.Id, program.GameId, program.CoachId, new LangStrDto(program.Title.En, program.Title.Et, program.Title.Ru), program.Description, program.Level.ToString(), program.Price);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CoachingProgramDto>>> GetAll()
    {
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var programs = await db.CoachingPrograms.Include(x => x.Game).Include(x => x.Coach)
            .OrderBy(x => x.Game.Slug)
            .ToListAsync();

        return programs
            .Select(x => new CoachingProgramDto(x.Id, x.Title.Translate(culture), x.Description, x.Game.Name.Translate(culture), x.Coach.DisplayName, x.Level.ToString(), x.Price))
            .ToList();
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<CoachingProgramDto>> Create(CoachingProgramCreateDto dto)
    {
        var level = Enum.TryParse<CoachingLevel>(dto.Level, true, out var parsed) ? parsed : CoachingLevel.Beginner;
        var program = new CoachingProgram
        {
            GameId = dto.GameId,
            CoachId = dto.CoachId,
            Description = dto.Description,
            Level = level,
            Price = dto.Price,
            Title = { En = dto.Title.En, Et = dto.Title.Et, Ru = dto.Title.Ru }
        };
        db.CoachingPrograms.Add(program);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = program.Id }, new CoachingProgramEditDto(program.Id, program.GameId, program.CoachId, new LangStrDto(program.Title.En, program.Title.Et, program.Title.Ru), program.Description, program.Level.ToString(), program.Price));
    }

    [HttpPut("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<CoachingProgramDto>> Update(Guid id, CoachingProgramUpdateDto dto)
    {
        var program = await db.CoachingPrograms.Include(x => x.Game).Include(x => x.Coach).FirstOrDefaultAsync(x => x.Id == id);
        if (program is null) return NotFound();

        var level = Enum.TryParse<CoachingLevel>(dto.Level, true, out var parsed) ? parsed : CoachingLevel.Beginner;
        program.GameId = dto.GameId;
        program.CoachId = dto.CoachId;
        program.Description = dto.Description;
        program.Level = level;
        program.Price = dto.Price;
        program.Title.En = dto.Title.En;
        program.Title.Et = dto.Title.Et;
        program.Title.Ru = dto.Title.Ru;
        program.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        await db.Entry(program).Reference(x => x.Game).LoadAsync();
        await db.Entry(program).Reference(x => x.Coach).LoadAsync();
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        return Ok(new CoachingProgramDto(program.Id, program.Title.Translate(culture), program.Description, program.Game.Name.Translate(culture), program.Coach.DisplayName, program.Level.ToString(), program.Price));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var program = await db.CoachingPrograms.Include(x => x.Lessons).Include(x => x.Enrollments).FirstOrDefaultAsync(x => x.Id == id);
        if (program is null) return NotFound();
        if (program.Lessons.Count > 0 || program.Enrollments.Count > 0)
        {
            return Conflict("Program has lessons or enrollments and cannot be deleted.");
        }

        db.CoachingPrograms.Remove(program);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
