using Asp.Versioning;
using App.BLL.Contracts;
using App.Domain;
using App.DTO.v1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.ApiControllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName)]
public class GamesController(IGameService gameService) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<GameEditDto>> Get(Guid id)
    {
        var game = await gameService.GetAsync(id);
        return game is null ? NotFound() : game;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<GameDto>>> GetAll() =>
        Ok(await gameService.GetAllAsync(Thread.CurrentThread.CurrentUICulture.Name));

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<GameDto>> Create(GameCreateDto dto)
    {
        var game = await gameService.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = game.Id }, game);
    }

    [HttpPut("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<GameDto>> Update(Guid id, GameUpdateDto dto)
    {
        var game = await gameService.UpdateAsync(id, dto, Thread.CurrentThread.CurrentUICulture.Name);
        return game is null ? NotFound() : Ok(game);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await gameService.DeleteAsync(id);
        return result switch
        {
            DeleteResult.Deleted => NoContent(),
            DeleteResult.Conflict => Conflict("Game has coaching programs and cannot be deleted."),
            _ => NotFound()
        };
    }
}
