using App.DTO.v1;
using App.Modules.Coaching.Application.Services;
using MediatR;

namespace App.Modules.Coaching.Application.Programs;

internal sealed class GetCoachingProgramHandler(ICoachingProgramService coachingProgramService)
    : IRequestHandler<GetCoachingProgramQuery, CoachingProgramEditDto?>
{
    public Task<CoachingProgramEditDto?> Handle(GetCoachingProgramQuery request, CancellationToken cancellationToken) =>
        coachingProgramService.GetAsync(request.Id);
}

internal sealed class ListCoachingProgramsHandler(ICoachingProgramService coachingProgramService)
    : IRequestHandler<ListCoachingProgramsQuery, IReadOnlyList<CoachingProgramDto>>
{
    public Task<IReadOnlyList<CoachingProgramDto>> Handle(ListCoachingProgramsQuery request, CancellationToken cancellationToken) =>
        coachingProgramService.GetAllAsync(request.Culture);
}

internal sealed class CreateCoachingProgramHandler(ICoachingProgramService coachingProgramService)
    : IRequestHandler<CreateCoachingProgramCommand, CoachingProgramEditDto>
{
    public Task<CoachingProgramEditDto> Handle(CreateCoachingProgramCommand request, CancellationToken cancellationToken) =>
        coachingProgramService.CreateAsync(request.Dto);
}

internal sealed class UpdateCoachingProgramHandler(ICoachingProgramService coachingProgramService)
    : IRequestHandler<UpdateCoachingProgramCommand, CoachingProgramDto?>
{
    public Task<CoachingProgramDto?> Handle(UpdateCoachingProgramCommand request, CancellationToken cancellationToken) =>
        coachingProgramService.UpdateAsync(request.Id, request.Dto, request.Culture);
}

internal sealed class DeleteCoachingProgramHandler(ICoachingProgramService coachingProgramService)
    : IRequestHandler<DeleteCoachingProgramCommand, DeleteCommandResult>
{
    public Task<DeleteCommandResult> Handle(DeleteCoachingProgramCommand request, CancellationToken cancellationToken) =>
        coachingProgramService.DeleteAsync(request.Id);
}
