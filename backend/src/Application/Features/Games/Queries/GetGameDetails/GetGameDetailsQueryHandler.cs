using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Application.Dto.Game;
using Mapster;
using Microsoft.Extensions.Logging;

namespace Application.Features.Games.Queries.GetGameDetails;

public record GetGameDetailsQuery(Guid GameId, long AppId) : IQuery<GameDetailsDto>
{
    public (bool IsValid, string ErrorMessage) Validate()
    {
        if (GameId == Guid.Empty)
        {
            return (false, ValidatorMessage.InvalidGuid);
        }

        return AppId < 0 
            ? (false, ValidatorMessage.MinValue(nameof(AppId), 0))
            : (true, string.Empty);
    }
}

internal sealed class GetGameDetailsQueryHandler : IQueryHandler<GetGameDetailsQuery, GameDetailsDto>
{
    private readonly IGameRepository _gameRepository;
    private readonly ISteamService _steamService;
    private readonly ILogger<GetGameDetailsQueryHandler> _logger;

    public GetGameDetailsQueryHandler(IGameRepository gameRepository, ISteamService steamService, ILogger<GetGameDetailsQueryHandler> logger)
    {
        _gameRepository = gameRepository;
        _steamService = steamService;
        _logger = logger;
    }

    public async Task<Result<GameDetailsDto>> Handle(GetGameDetailsQuery request, CancellationToken cancellationToken)
    {
        var gameTask = _gameRepository.GetByIdAsNoTrackingAsync(request.GameId, cancellationToken);
        var playerCountTask = _steamService.GetNumberOfCurrentPlayersAsync(request.AppId);
        var gameReviewsTask = _steamService.GetReviewsAsync(request.AppId);

        await Task.WhenAll(gameTask, playerCountTask, gameReviewsTask);

        var game = await gameTask;
        var playerCount = await playerCountTask;
        var gameReviews = await gameReviewsTask;
        
        if (game is null)
        {
            _logger.LogWarning("Game with ID {GameId} not found", request.GameId);
            return Result<GameDetailsDto>.Failure(ErrorMessage.NotFound);
        }

        var dto = game.Adapt<GameDetailsDto>();
        dto.ActivePlayers = playerCount;
        dto.TotalReviews = gameReviews?.TotalReviews ?? 0;
        dto.AverageReviews = gameReviews?.AverageReviews ?? 0;

        return Result<GameDetailsDto>.Success(dto);
    }
}