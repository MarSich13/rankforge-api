using Asp.Versioning;
using App.Domain;
using App.DTO.v1;
using App.Modules.Users.Application.Users;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.ApiControllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
public class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> Get([FromQuery] string? role = null) =>
        Ok(await mediator.Send(new ListUsersQuery(role)));
}
