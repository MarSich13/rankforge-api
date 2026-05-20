using App.DTO.v1;
using App.Modules.Coaching.Application.Services;
using MediatR;

namespace App.Modules.Coaching.Application.Games;

internal sealed class GetGameHandler(IGameService gameService) : IRequestHandler<GetGameQuery, GameEditDto?>
{
    public Task<GameEditDto?> Handle(GetGameQuery request, CancellationToken cancellationToken) =>
        gameService.GetAsync(request.Id);
}

internal sealed class ListGamesHandler(IGameService gameService) : IRequestHandler<ListGamesQuery, IReadOnlyList<GameDto>>
{
    public Task<IReadOnlyList<GameDto>> Handle(ListGamesQuery request, CancellationToken cancellationToken) =>
        gameService.GetAllAsync(request.Culture);
}

internal sealed class CreateGameHandler(IGameService gameService) : IRequestHandler<CreateGameCommand, GameEditDto>
{
    public Task<GameEditDto> Handle(CreateGameCommand request, CancellationToken cancellationToken) =>
        gameService.CreateAsync(request.Dto);
}

internal sealed class UpdateGameHandler(IGameService gameService) : IRequestHandler<UpdateGameCommand, GameDto?>
{
    public Task<GameDto?> Handle(UpdateGameCommand request, CancellationToken cancellationToken) =>
        gameService.UpdateAsync(request.Id, request.Dto, request.Culture);
}

internal sealed class DeleteGameHandler(IGameService gameService) : IRequestHandler<DeleteGameCommand, DeleteCommandResult>
{
    public Task<DeleteCommandResult> Handle(DeleteGameCommand request, CancellationToken cancellationToken) =>
        gameService.DeleteAsync(request.Id);
}
