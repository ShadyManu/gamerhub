using Application.Commons.Interfaces.Repositories;
using Domain.Entities;

namespace Infrastructure.Data.Repositories;

public class FeedbackRepository(ApplicationDbContext context) 
    : BaseRepository<FeedbackEntity>(context), IFeedbackRepository;