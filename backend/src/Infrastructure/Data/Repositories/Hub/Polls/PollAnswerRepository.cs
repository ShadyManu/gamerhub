using Application.Commons.Interfaces.Repositories.Hub.Polls;
using Domain.Entities.Hub.Polls;

namespace Infrastructure.Data.Repositories.Hub.Polls;

public class PollAnswerRepository(ApplicationDbContext context) 
    : BaseRepository<PollAnswerEntity>(context), IPollAnswerRepository;