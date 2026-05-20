using App.DTO.v1;
using App.Modules.Coaching.Application;
using MediatR;

namespace App.Modules.Coaching.Application.Games;

public record GetGameQuery(Guid Id) : IRequest<GameEditDto?>;

public record ListGamesQuery(string Culture) : IRequest<IReadOnlyList<GameDto>>;

public record CreateGameCommand(GameCreateDto Dto) : IRequest<GameEditDto>;

public record UpdateGameCommand(Guid Id, GameUpdateDto Dto, string Culture) : IRequest<GameDto?>;

public record DeleteGameCommand(Guid Id) : IRequest<DeleteCommandResult>;
