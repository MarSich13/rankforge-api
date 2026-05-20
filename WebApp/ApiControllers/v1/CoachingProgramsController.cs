using Asp.Versioning;
using App.Domain;
using App.DTO.v1;
using App.Modules.Coaching.Application;
using App.Modules.Coaching.Application.Programs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.ApiControllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName)]
public class CoachingProgramsController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<CoachingProgramEditDto>> Get(Guid id)
    {
        var program = await mediator.Send(new GetCoachingProgramQuery(id));
        return program is null ? NotFound() : program;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CoachingProgramDto>>> GetAll() =>
        Ok(await mediator.Send(new ListCoachingProgramsQuery(Thread.CurrentThread.CurrentUICulture.Name)));

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<CoachingProgramDto>> Create(CoachingProgramCreateDto dto)
    {
        var program = await mediator.Send(new CreateCoachingProgramCommand(dto));
        return CreatedAtAction(nameof(Get), new { id = program.Id }, program);
    }

    [HttpPut("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<CoachingProgramDto>> Update(Guid id, CoachingProgramUpdateDto dto)
    {
        var program = await mediator.Send(new UpdateCoachingProgramCommand(id, dto, Thread.CurrentThread.CurrentUICulture.Name));
        return program is null ? NotFound() : Ok(program);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await mediator.Send(new DeleteCoachingProgramCommand(id));
        return result switch
        {
            DeleteCommandResult.Deleted => NoContent(),
            DeleteCommandResult.Conflict => Conflict("Program cannot be deleted because it is still referenced."),
            _ => NotFound()
        };
    }
}
