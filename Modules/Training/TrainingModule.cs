using App.Modules.Training.Application;
using App.Modules.Training.Application.GameplayReviews;
using App.Modules.Training.Application.GameplaySubmissions;
using App.Modules.Training.Application.RankProgressEntries;
using App.Modules.Training.Application.TrainingTasks;
using Microsoft.Extensions.DependencyInjection;

namespace App.Modules.Training;

public static class TrainingModule
{
    public static IServiceCollection AddTrainingModule(this IServiceCollection services)
    {
        services.AddScoped<IGameplaySubmissionService, GameplaySubmissionService>();
        services.AddScoped<IGameplayReviewService, GameplayReviewService>();
        services.AddScoped<IRankProgressService, RankProgressService>();
        services.AddScoped<ITrainingTaskService, TrainingTaskService>();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(TrainingModuleMarker).Assembly));
        return services;
    }
}
