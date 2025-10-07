using Domain.Entities;
using Domain.Entities.Hub.Polls;
using Domain.Entities.Hub.Rooms;
using Domain.Entities.Hub.Sessions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public virtual DbSet<GameEntity> Games { get; init; }
    public virtual DbSet<EmptyGameEntity> EmptyGames { get; init; }
    
    public virtual DbSet<RoomEntity> Rooms { get; init; }
    public virtual DbSet<RoomParticipantEntity> RoomParticipants { get; init; }
    
    public virtual DbSet<SessionEntity> Sessions { get; init; }
    public virtual DbSet<SessionParticipantEntity> SessionParticipants { get; init; }
    public virtual DbSet<SessionFileResourceEntity> SessionFileResources { get; init; }
    
    public virtual DbSet<PollEntity> Polls { get; init; }
    public virtual DbSet<PollOptionEntity> PollOptions { get; init; }
    public virtual DbSet<PollAnswerEntity> PollAnswers { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Every class that inherits from IEntityTypeConfiguration will be automatically configured
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}