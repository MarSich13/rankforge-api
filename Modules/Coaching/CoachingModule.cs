using App.Modules.Coaching.Application;
using App.Modules.Coaching.Application.Enrollments;
using App.Modules.Coaching.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace App.Modules.Coaching;

public static class CoachingModule
{
    public static IServiceCollection AddCoachingModule(this IServiceCollection services)
    {
        services.AddScoped<IGameService, GameService>();
        services.AddScoped<ICoachingProgramService, CoachingProgramService>();
        services.AddScoped<ILessonService, LessonService>();
        services.AddScoped<IEnrollmentService, EnrollmentService>();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CoachingModuleMarker).Assembly));

        return services;
    }
}
