using Asp.Versioning;
using App.Domain;
using App.DTO.v1;
using App.Modules.Training.Application;
using App.Modules.Training.Application.GameplaySubmissions;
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
public class GameplaySubmissionsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GameplaySubmissionDto>>> GetAll()
        => Ok(await mediator.Send(new ListGameplaySubmissionsQuery(CurrentUser())));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GameplaySubmissionDto>> Get(Guid id)
    {
        var result = await mediator.Send(new GetGameplaySubmissionQuery(id, CurrentUser()));
        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<GameplaySubmissionDto>> Create(GameplaySubmissionCreateDto dto)
    {
        var result = await mediator.Send(new CreateGameplaySubmissionCommand(dto, CurrentUser()));
        return ToActionResult(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<GameplaySubmissionDto>> Update(Guid id, GameplaySubmissionUpdateDto dto)
    {
        var result = await mediator.Send(new UpdateGameplaySubmissionCommand(id, dto, CurrentUser()));
        return ToActionResult(result, value => Ok(value));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await mediator.Send(new DeleteGameplaySubmissionCommand(id, CurrentUser()));
        return ToIActionResult(result, _ => NoContent());
    }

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
