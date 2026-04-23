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
public class GamesController(AppDbContext db) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<GameEditDto>> Get(Guid id)
    {
        var game = await db.Games.FirstOrDefaultAsync(x => x.Id == id);
        if (game is null) return NotFound();

        return new GameEditDto(game.Id, game.Slug, new LangStrDto(game.Name.En, game.Name.Et, game.Name.Ru));
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<GameDto>>> GetAll()
    {
        var culture = Thread.CurrentThread.CurrentUICulture.Name;
        var games = await db.Games.OrderBy(x => x.Slug)
            .ToListAsync();

        return games
            .Select(x => new GameDto(x.Id, x.Slug, x.Name.Translate(culture)))
            .ToList();
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<GameDto>> Create(GameCreateDto dto)
    {
        var game = new Game { Slug = dto.Slug, Name = { En = dto.Name.En, Et = dto.Name.Et, Ru = dto.Name.Ru } };
        db.Games.Add(game);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = game.Id }, new GameEditDto(game.Id, game.Slug, new LangStrDto(game.Name.En, game.Name.Et, game.Name.Ru)));
    }

    [HttpPut("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<GameDto>> Update(Guid id, GameUpdateDto dto)
    {
        var game = await db.Games.FirstOrDefaultAsync(x => x.Id == id);
        if (game is null) return NotFound();

        game.Slug = dto.Slug;
        game.Name.En = dto.Name.En;
        game.Name.Et = dto.Name.Et;
        game.Name.Ru = dto.Name.Ru;
        game.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return Ok(new GameDto(game.Id, game.Slug, game.Name.Translate(Thread.CurrentThread.CurrentUICulture.Name)));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var game = await db.Games.Include(x => x.CoachingPrograms).FirstOrDefaultAsync(x => x.Id == id);
        if (game is null) return NotFound();
        if (game.CoachingPrograms.Count > 0)
        {
            return Conflict("Game has coaching programs and cannot be deleted.");
        }

        db.Games.Remove(game);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
