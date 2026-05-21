using Asp.Versioning;
using App.Domain;
using App.DTO.v1;
using App.Modules.Training.Application;
using App.Modules.Training.Application.RankProgressEntries;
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
public class RankProgressController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RankProgressDto>>> GetAll() =>
        Ok(await mediator.Send(new ListRankProgressQuery(CurrentUser(), CurrentCulture())));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RankProgressDto>> Get(Guid id) =>
        ToActionResult(await mediator.Send(new GetRankProgressQuery(id, CurrentUser(), CurrentCulture())));

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = $"{AppRoles.Admin},{AppRoles.Coach}")]
    public async Task<ActionResult<RankProgressDto>> Create(RankProgressCreateDto dto)
    {
        var result = await mediator.Send(new CreateRankProgressCommand(dto, CurrentUser(), CurrentCulture()));
        return ToActionResult(result, value => CreatedAtAction(nameof(Get), new { id = value.Id }, value));
    }

    [HttpPut("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = $"{AppRoles.Admin},{AppRoles.Coach}")]
    public async Task<ActionResult<RankProgressDto>> Update(Guid id, RankProgressUpdateDto dto) =>
        ToActionResult(await mediator.Send(new UpdateRankProgressCommand(id, dto, CurrentUser(), CurrentCulture())), value => Ok(value));

    [HttpDelete("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = $"{AppRoles.Admin},{AppRoles.Coach}")]
    public async Task<IActionResult> Delete(Guid id) =>
        ToIActionResult(await mediator.Send(new DeleteRankProgressCommand(id, CurrentUser())), _ => NoContent());

    private TrainingUserContext CurrentUser() =>
        new(User.UserId(), User.IsInRole(AppRoles.Admin), User.IsInRole(AppRoles.Coach));

    private static string CurrentCulture() => Thread.CurrentThread.CurrentUICulture.Name;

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
