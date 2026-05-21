using Asp.Versioning;
using App.Domain;
using App.DTO.v1;
using App.Modules.Training.Application;
using App.Modules.Training.Application.GameplayReviews;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Extensions;
using WebApp.Services;

namespace WebApp.ApiControllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName)]
public class GameplayReviewsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GameplayReviewDto>>> GetAll() =>
        Ok(await mediator.Send(new ListGameplayReviewsQuery(CurrentUser())));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GameplayReviewDto>> Get(Guid id) =>
        ToActionResult(await mediator.Send(new GetGameplayReviewQuery(id, CurrentUser())));

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = $"{AppRoles.Admin},{AppRoles.Coach}")]
    public async Task<ActionResult<GameplayReviewDto>> Create(GameplayReviewCreateDto dto)
    {
        var result = await mediator.Send(new CreateGameplayReviewCommand(dto, CurrentUser()));
        return ToActionResult(result, value => CreatedAtAction(nameof(Get), new { id = value.Id }, value));
    }

    [HttpPut("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = $"{AppRoles.Admin},{AppRoles.Coach}")]
    public async Task<ActionResult<GameplayReviewDto>> Update(Guid id, GameplayReviewUpdateDto dto) =>
        ToActionResult(await mediator.Send(new UpdateGameplayReviewCommand(id, dto, CurrentUser())), value => Ok(value));

    [HttpDelete("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = $"{AppRoles.Admin},{AppRoles.Coach}")]
    public async Task<IActionResult> Delete(Guid id) =>
        ToIActionResult(await mediator.Send(new DeleteGameplayReviewCommand(id, CurrentUser())), _ => NoContent());

    private TrainingUserContext CurrentUser() =>
        new(User.UserId(), User.IsInRole(AppRoles.Admin), User.IsInRole(AppRoles.Coach));

    private ActionResult<T> ToActionResult<T>(TrainingResult<T> result) =>
        result.Status switch
        {
            TrainingResultStatus.Success => result.Value!,
            TrainingResultStatus.NotFound => NotFound(result.Message),
            TrainingResultStatus.Forbidden => Forbid(),
            TrainingResultStatus.Conflict => Conflict(result.Message),
            _ => Problem()
        };

    private ActionResult<T> ToActionResult<T>(TrainingResult<T> result, Func<T, ActionResult> onSuccess) =>
        result.Status switch
        {
            TrainingResultStatus.Success => onSuccess(result.Value!),
            TrainingResultStatus.NotFound => NotFound(result.Message),
            TrainingResultStatus.Forbidden => Forbid(),
            TrainingResultStatus.Conflict => Conflict(result.Message),
            _ => Problem()
        };

    private IActionResult ToIActionResult<T>(TrainingResult<T> result, Func<T, IActionResult> onSuccess) =>
        result.Status switch
        {
            TrainingResultStatus.Success => onSuccess(result.Value!),
            TrainingResultStatus.NotFound => NotFound(result.Message),
            TrainingResultStatus.Forbidden => Forbid(),
            TrainingResultStatus.Conflict => Conflict(result.Message),
            _ => Problem()
        };
}
