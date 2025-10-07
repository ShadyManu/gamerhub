using Application.Dto.Game;
using Domain.Entities;

namespace Application.Commons.Interfaces.Repositories;

public interface IGameRepository : IRepository<GameEntity>
{
    Task<List<GameEntity>> GetAllPreviewsFilteredByNameAsync(string name, short skip, CancellationToken cancellationToken);
}