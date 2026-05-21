using App.DTO.v1;
using MediatR;

namespace App.Modules.Training.Application.RankProgressEntries;

internal sealed class ListRankProgressHandler(IRankProgressService service)
    : IRequestHandler<ListRankProgressQuery, IReadOnlyList<RankProgressDto>>
{
    public Task<IReadOnlyList<RankProgressDto>> Handle(ListRankProgressQuery request, CancellationToken cancellationToken) =>
        service.GetAllAsync(request.User, request.Culture);
}

internal sealed class GetRankProgressHandler(IRankProgressService service)
    : IRequestHandler<GetRankProgressQuery, TrainingResult<RankProgressDto>>
{
    public Task<TrainingResult<RankProgressDto>> Handle(GetRankProgressQuery request, CancellationToken cancellationToken) =>
        service.GetAsync(request.Id, request.User, request.Culture);
}

internal sealed class CreateRankProgressHandler(IRankProgressService service)
    : IRequestHandler<CreateRankProgressCommand, TrainingResult<RankProgressDto>>
{
    public Task<TrainingResult<RankProgressDto>> Handle(CreateRankProgressCommand request, CancellationToken cancellationToken) =>
        service.CreateAsync(request.Dto, request.User, request.Culture);
}

internal sealed class UpdateRankProgressHandler(IRankProgressService service)
    : IRequestHandler<UpdateRankProgressCommand, TrainingResult<RankProgressDto>>
{
    public Task<TrainingResult<RankProgressDto>> Handle(UpdateRankProgressCommand request, CancellationToken cancellationToken) =>
        service.UpdateAsync(request.Id, request.Dto, request.User, request.Culture);
}

internal sealed class DeleteRankProgressHandler(IRankProgressService service)
    : IRequestHandler<DeleteRankProgressCommand, TrainingResult<Unit>>
{
    public Task<TrainingResult<Unit>> Handle(DeleteRankProgressCommand request, CancellationToken cancellationToken) =>
        service.DeleteAsync(request.Id, request.User);
}
