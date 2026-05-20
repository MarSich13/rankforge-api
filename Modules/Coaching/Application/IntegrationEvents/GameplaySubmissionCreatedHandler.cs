using App.Contracts.DAL;
using App.Contracts.IntegrationEvents;
using MediatR;
using Microsoft.Extensions.Logging;

namespace App.Modules.Coaching.Application.IntegrationEvents;

internal sealed class GameplaySubmissionCreatedHandler(
    IAppUnitOfWork unitOfWork,
    ILogger<GameplaySubmissionCreatedHandler> logger)
    : INotificationHandler<GameplaySubmissionCreatedNotification>
{
    public async Task Handle(GameplaySubmissionCreatedNotification notification, CancellationToken cancellationToken)
    {
        var program = await unitOfWork.CoachingPrograms.FindWithGameAndCoachAsync(notification.CoachingProgramId);
        if (program is null)
        {
            logger.LogWarning(
                "Gameplay submission {GameplaySubmissionId} was created for missing coaching program {CoachingProgramId}.",
                notification.GameplaySubmissionId,
                notification.CoachingProgramId);
            return;
        }

        logger.LogInformation(
            "Gameplay submission {GameplaySubmissionId} was created for coaching program {CoachingProgramId} and coach {CoachId}.",
            notification.GameplaySubmissionId,
            notification.CoachingProgramId,
            program.CoachId);
    }
}
