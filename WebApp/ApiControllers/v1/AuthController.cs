using Asp.Versioning;
using App.DTO.v1;
using App.Modules.Users.Application.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.ApiControllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto) =>
        ToActionResult(await mediator.Send(new RegisterCommand(dto)));

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto) =>
        ToActionResult(await mediator.Send(new LoginCommand(dto)));

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponseDto>> Refresh(RefreshTokenDto dto) =>
        ToActionResult(await mediator.Send(new RefreshTokenCommand(dto)));

    private ActionResult<AuthResponseDto> ToActionResult(AuthResult result)
    {
        return result.Failure switch
        {
            AuthFailure.None => result.Response!,
            AuthFailure.Conflict => Conflict(result.ErrorMessage),
            AuthFailure.Unauthorized => Unauthorized(result.ErrorMessage),
            _ => BadRequest(result.ErrorMessage)
        };
    }
}
