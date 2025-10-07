using Application.Commons.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Data.Repositories;

public class EmptyGameRepository(ApplicationDbContext context) 
    : BaseRepository<EmptyGameEntity>(context), IEmptyGameRepository;