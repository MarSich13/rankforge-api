using Asp.Versioning;
using App.Domain;
using App.DTO.v1;
using App.Modules.Coaching.Application;
using App.Modules.Coaching.Application.Enrollments;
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
public class EnrollmentsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EnrollmentDto>>> GetAll() =>
        Ok(await mediator.Send(new ListEnrollmentsQuery(CurrentUser(), CurrentCulture())));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EnrollmentDto>> Get(Guid id)
    {
        var enrollment = await mediator.Send(new GetEnrollmentQuery(id, CurrentUser(), CurrentCulture()));
        return enrollment is null ? NotFound() : enrollment;
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<EnrollmentDto>> Create(EnrollmentCreateDto dto)
    {
        var enrollment = await mediator.Send(new CreateEnrollmentCommand(dto, CurrentCulture()));
        return enrollment is null ? BadRequest() : CreatedAtAction(nameof(Get), new { id = enrollment.Id }, enrollment);
    }

    [HttpPut("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<EnrollmentDto>> Update(Guid id, EnrollmentUpdateDto dto)
    {
        var enrollment = await mediator.Send(new UpdateEnrollmentCommand(id, dto, CurrentCulture()));
        return enrollment is null ? NotFound() : Ok(enrollment);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(Guid id) =>
        await mediator.Send(new DeleteEnrollmentCommand(id)) ? NoContent() : NotFound();

    private CoachingUserContext CurrentUser() =>
        new(User.UserId(), User.IsInRole(AppRoles.Admin), User.IsInRole(AppRoles.Coach));

    private static string CurrentCulture() => Thread.CurrentThread.CurrentUICulture.Name;
}
