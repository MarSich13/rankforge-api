using App.DTO.v1;
using MediatR;

namespace App.Modules.Coaching.Application.Enrollments;

public record ListEnrollmentsQuery(CoachingUserContext User, string Culture) : IRequest<IReadOnlyList<EnrollmentDto>>;
public record GetEnrollmentQuery(Guid Id, CoachingUserContext User, string Culture) : IRequest<EnrollmentDto?>;
public record CreateEnrollmentCommand(EnrollmentCreateDto Dto, string Culture) : IRequest<EnrollmentDto?>;
public record UpdateEnrollmentCommand(Guid Id, EnrollmentUpdateDto Dto, string Culture) : IRequest<EnrollmentDto?>;
public record DeleteEnrollmentCommand(Guid Id) : IRequest<bool>;
