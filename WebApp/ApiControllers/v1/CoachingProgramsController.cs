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
public class CoachingProgramsController(ICoachingProgramService coachingProgramService) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<CoachingProgramEditDto>> Get(Guid id)
    {
        var program = await coachingProgramService.GetAsync(id);
        return program is null ? NotFound() : program;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CoachingProgramDto>>> GetAll() =>
        Ok(await coachingProgramService.GetAllAsync(Thread.CurrentThread.CurrentUICulture.Name));

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<CoachingProgramDto>> Create(CoachingProgramCreateDto dto)
    {
        var program = await coachingProgramService.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = program.Id }, program);
    }

    [HttpPut("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<ActionResult<CoachingProgramDto>> Update(Guid id, CoachingProgramUpdateDto dto)
    {
        var program = await coachingProgramService.UpdateAsync(id, dto, Thread.CurrentThread.CurrentUICulture.Name);
        return program is null ? NotFound() : Ok(program);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await coachingProgramService.DeleteAsync(id);
        return result switch
        {
            DeleteResult.Deleted => NoContent(),
            DeleteResult.Conflict => Conflict("Program has lessons or enrollments and cannot be deleted."),
            _ => NotFound()
        };
    }
}
