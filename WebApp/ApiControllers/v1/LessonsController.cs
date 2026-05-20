using Asp.Versioning;
using App.Domain;
using App.DTO.v1;
using App.Modules.Coaching.Application;
using App.Modules.Coaching.Application.Lessons;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.ApiControllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName)]
public class LessonsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<LessonDto>>> GetAll(Guid? coachingProgramId = null) =>
        Ok(await mediator.Send(new ListLessonsQuery(Thread.CurrentThread.CurrentUICulture.Name, coachingProgramId)));

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<LessonEditDto>> Get(Guid id)
    {
        var lesson = await mediator.Send(new GetLessonQuery(id));
        return lesson is null ? NotFound() : lesson;
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<LessonDto>> Create(LessonCreateDto dto)
    {
        var lesson = await mediator.Send(new CreateLessonCommand(dto));
        return CreatedAtAction(nameof(Get), new { id = lesson.Id }, lesson);
    }

    [HttpPut("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<LessonDto>> Update(Guid id, LessonUpdateDto dto)
    {
        var lesson = await mediator.Send(new UpdateLessonCommand(id, dto, Thread.CurrentThread.CurrentUICulture.Name));
        return lesson is null ? NotFound() : Ok(lesson);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await mediator.Send(new DeleteLessonCommand(id));
        return result == DeleteCommandResult.Deleted ? NoContent() : NotFound();
    }
}
