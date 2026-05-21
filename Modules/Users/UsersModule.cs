using App.Modules.Users.Application;
using App.Modules.Users.Application.Auth;
using App.Modules.Users.Application.Users;
using Microsoft.Extensions.DependencyInjection;

namespace App.Modules.Users;

public static class UsersModule
{
    public static IServiceCollection AddUsersModule(this IServiceCollection services)
    {
        services.AddScoped<TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserDirectoryService, UserDirectoryService>();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(UsersModuleMarker).Assembly));
        return services;
    }
}
