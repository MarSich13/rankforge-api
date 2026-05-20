using App.DTO.v1;
using App.Modules.Coaching.Application;
using MediatR;

namespace App.Modules.Coaching.Application.Programs;

public record GetCoachingProgramQuery(Guid Id) : IRequest<CoachingProgramEditDto?>;

public record ListCoachingProgramsQuery(string Culture) : IRequest<IReadOnlyList<CoachingProgramDto>>;

public record CreateCoachingProgramCommand(CoachingProgramCreateDto Dto) : IRequest<CoachingProgramEditDto>;

public record UpdateCoachingProgramCommand(Guid Id, CoachingProgramUpdateDto Dto, string Culture) : IRequest<CoachingProgramDto?>;

public record DeleteCoachingProgramCommand(Guid Id) : IRequest<DeleteCommandResult>;
