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
public class GamesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<GameDto>>> Get()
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
        return CreatedAtAction(nameof(Get), new GameDto(game.Id, game.Slug, game.Name.En));
    }
}
