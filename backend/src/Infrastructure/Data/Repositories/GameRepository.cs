using Application.Commons.Interfaces.Repositories;
using Application.Dto.Game;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories;

public class GameRepository(ApplicationDbContext context)
    : BaseRepository<GameEntity>(context), IGameRepository
{
    public async Task<List<GameEntity>> GetAllPreviewsFilteredByNameAsync(string name, short skip, CancellationToken cancellationToken)
    {
        return await context
            .Games
            .AsQueryable()
            .AsNoTracking()
            .Where(e => e.Name.ToLower().Contains(name))
            .Skip(skip)
            .Take(10)
            .OrderBy(e => e.Name)
            .ToListAsync(cancellationToken);
    }
}