using Application.Commons.Constants;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories;
using Application.Commons.Result;
using Application.Dto.Game;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Games.Queries.GetAllPreviewsFilteredByName;

public sealed record GetAllPreviewsFilteredByNameQuery(string Name, short Skip) : IQuery<List<GamePreviewDto>>
{
    public (bool IsValid, string ErrorMessage) Validate()
    {
        if (Skip < 0)
        {
            return (false, ValidatorMessage.MinValue(nameof(Skip), 0));
        }
        
        return Name.Length switch
        {
            < DbConstraint.MinGameNameLength => (false,
                ValidatorMessage.MinLength(nameof(Name), DbConstraint.MinGameNameLength)),
            > DbConstraint.MaxGameNameLength => (false,
                ValidatorMessage.MaxLength(nameof(Name), DbConstraint.MaxGameNameLength)),
            _ => (true, string.Empty)
        };
    }
}

internal sealed class GetAllPreviewsFilteredByNameQueryHandler : IQueryHandler<GetAllPreviewsFilteredByNameQuery, List<GamePreviewDto>>
{
    private readonly IGameRepository _repository;
    private readonly ILogger<GetAllPreviewsFilteredByNameQueryHandler> _logger;

    public GetAllPreviewsFilteredByNameQueryHandler(IGameRepository repository, ILogger<GetAllPreviewsFilteredByNameQueryHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Result<List<GamePreviewDto>>> Handle(GetAllPreviewsFilteredByNameQuery request, CancellationToken cancellationToken)
    {
        var nameToSearch = request.Name.ToLower();
        
        // TODO : Add FullText - FreeText
        var result =
            (await _repository.GetAllPreviewsFilteredByNameAsync(nameToSearch, request.Skip, cancellationToken))
                .Select(e => new GamePreviewDto
                {
                    Id = e.Id,
                    AppId = e.AppId,
                    Name = e.Name,
                    SmallDescription = e.SmallDescription,
                    ImageUrl = e.ImageUrl
                })
                .ToList();
        
        return Result<List<GamePreviewDto>>.Success(result);
    }
}