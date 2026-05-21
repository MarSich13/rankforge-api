using App.DTO.v1;
using MediatR;

namespace App.Modules.Training.Application.RankProgressEntries;

public record ListRankProgressQuery(TrainingUserContext User, string Culture) : IRequest<IReadOnlyList<RankProgressDto>>;
public record GetRankProgressQuery(Guid Id, TrainingUserContext User, string Culture) : IRequest<TrainingResult<RankProgressDto>>;
public record CreateRankProgressCommand(RankProgressCreateDto Dto, TrainingUserContext User, string Culture) : IRequest<TrainingResult<RankProgressDto>>;
public record UpdateRankProgressCommand(Guid Id, RankProgressUpdateDto Dto, TrainingUserContext User, string Culture) : IRequest<TrainingResult<RankProgressDto>>;
public record DeleteRankProgressCommand(Guid Id, TrainingUserContext User) : IRequest<TrainingResult<Unit>>;
