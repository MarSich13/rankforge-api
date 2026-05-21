using App.Modules.Communication.Application;
using App.Modules.Communication.Application.Conversations;
using Microsoft.Extensions.DependencyInjection;

namespace App.Modules.Communication;

public static class CommunicationModule
{
    public static IServiceCollection AddCommunicationModule(this IServiceCollection services)
    {
        services.AddScoped<IConversationService, ConversationService>();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CommunicationModuleMarker).Assembly));
        return services;
    }
}
