using Asp.Versioning;
using App.DAL.EF;
using App.Domain;
using App.DTO.v1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Services;

namespace WebApp.ApiControllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize(AuthenticationSchemes = JwtAuthenticationHandler.SchemeName, Roles = AppRoles.Admin)]
public class UsersController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDto>>> Get([FromQuery] string? role = null)
    {
        var query = db.AppUsers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(role))
        {
            query = query.Where(x => x.Role == role);
        }

        return await query
            .OrderBy(x => x.DisplayName)
            .Select(x => new UserDto(x.Id, x.Email, x.DisplayName, x.Role))
            .ToListAsync();
    }
}
