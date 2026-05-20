using Asp.Versioning;
using App.Domain;
using App.DTO.v1;
using App.Modules.Training.Application;
using App.Modules.Training.Application.TrainingTasks;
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
public class TrainingTasksController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrainingTaskDto>>> GetAll()
        => Ok(await mediator.Send(new ListTrainingTasksQuery(CurrentUser(), CurrentCulture())));

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = $"{AppRoles.Admin},{AppRoles.Coach}")]
    public async Task<ActionResult<TrainingTaskDto>> Create(TrainingTaskCreateDto dto)
    {
        var result = await mediator.Send(new CreateTrainingTaskCommand(dto, CurrentUser(), CurrentCulture()));
        return ToActionResult(result, value => CreatedAtAction(nameof(Get), new { id = value.Id }, value));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TrainingTaskDto>> Get(Guid id)
    {
        var result = await mediator.Send(new GetTrainingTaskQuery(id, CurrentUser(), CurrentCulture()));
        return ToActionResult(result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = $"{AppRoles.Admin},{AppRoles.Coach}")]
    public async Task<ActionResult<TrainingTaskDto>> Update(Guid id, TrainingTaskUpdateDto dto)
    {
        var result = await mediator.Send(new UpdateTrainingTaskCommand(id, dto, CurrentUser(), CurrentCulture()));
        return ToActionResult(result, value => Ok(value));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = $"{AppRoles.Admin},{AppRoles.Coach}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await mediator.Send(new DeleteTrainingTaskCommand(id, CurrentUser()));
        return ToIActionResult(result, _ => NoContent());
    }

    [HttpPost("{id:guid}/submissions")]
    public async Task<ActionResult<TaskSubmissionDto>> Submit(Guid id, TaskSubmissionCreateDto dto)
    {
        var result = await mediator.Send(new SubmitTrainingTaskCommand(id, dto, CurrentUser()));
        return ToActionResult(result);
    }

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
