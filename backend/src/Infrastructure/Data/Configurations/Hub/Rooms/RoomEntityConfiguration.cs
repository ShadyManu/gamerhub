using Application.Commons.Constants;
using Domain.Entities;
using Domain.Entities.Hub.Rooms;
using Domain.Entities.Hub.Sessions;
using Infrastructure.Data.Configurations.Common;
using Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Hub.Rooms;

public class RoomEntityConfiguration : BaseEntityConfiguration<RoomEntity>
{
    public override void Configure(EntityTypeBuilder<RoomEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(TableNames.Rooms, SchemaNames.AppSchema);

        // Relationships
        builder.HasOne<GameEntity>(e => e.Game)
            .WithMany()
            .HasForeignKey(e => e.GameId)
            .IsRequired(true);

        builder.HasMany<RoomParticipantEntity>(e => e.Participants)
            .WithOne(e => e.Room)
            .HasForeignKey(e => e.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany<SessionEntity>(e => e.Sessions)
            .WithOne()
            .HasForeignKey(e => e.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        // Properties
        builder.Property(e => e.Name)
            .IsRequired(true)
            .HasMaxLength(DbConstraint.MaxRoomNameLength);
    }
}