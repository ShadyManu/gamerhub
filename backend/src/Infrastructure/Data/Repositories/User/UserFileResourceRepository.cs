using Application.Commons.Interfaces.Repositories.User;
using Domain.Entities.User;

namespace Infrastructure.Data.Repositories.User;

public class UserFileResourceRepository(ApplicationDbContext context) 
    : BaseRepository<UserFileResourceEntity>(context), IUserFileResourceRepository;