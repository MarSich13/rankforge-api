using Asp.Versioning;
using App.Domain;
using App.DTO.v1;
using App.Modules.Coaching.Application;
using App.Modules.Coaching.Application.Games;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.ApiControllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName)]
public class GamesController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<GameEditDto>> Get(Guid id)
    {
        var game = await mediator.Send(new GetGameQuery(id));
        return game is null ? NotFound() : game;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<GameDto>>> GetAll() =>
        Ok(await mediator.Send(new ListGamesQuery(Thread.CurrentThread.CurrentUICulture.Name)));

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<GameDto>> Create(GameCreateDto dto)
    {
        var game = await mediator.Send(new CreateGameCommand(dto));
        return CreatedAtAction(nameof(Get), new { id = game.Id }, game);
    }

    [HttpPut("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<GameDto>> Update(Guid id, GameUpdateDto dto)
    {
        var game = await mediator.Send(new UpdateGameCommand(id, dto, Thread.CurrentThread.CurrentUICulture.Name));
        return game is null ? NotFound() : Ok(game);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await mediator.Send(new DeleteGameCommand(id));
        return result switch
        {
            DeleteCommandResult.Deleted => NoContent(),
            DeleteCommandResult.Conflict => Conflict("Game has coaching programs and cannot be deleted."),
            _ => NotFound()
        };
    }
}
