using App.DAL.EF;
using App.Domain;
using App.DTO.v1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Services;

namespace WebApp.ApiControllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName)]
public class CoachingProgramsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CoachingProgramDto>>> Get()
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
        return CreatedAtAction(nameof(Get), new { id = program.Id }, null);
    }
}
