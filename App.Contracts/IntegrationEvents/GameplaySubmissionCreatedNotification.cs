using MediatR;

namespace App.Contracts.IntegrationEvents;

public sealed record GameplaySubmissionCreatedNotification(
    Guid GameplaySubmissionId,
    Guid EnrollmentId,
    Guid CoachingProgramId,
    Guid StudentId,
    DateTime CreatedAtUtc) : INotification;
