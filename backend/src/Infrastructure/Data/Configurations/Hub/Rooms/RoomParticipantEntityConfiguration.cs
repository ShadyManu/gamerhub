using Domain.Entities;
using Domain.Entities.Hub.Rooms;
using Infrastructure.Data.Configurations.Common;
using Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Hub.Rooms;

public class RoomParticipantEntityConfiguration : BaseEntityConfiguration<RoomParticipantEntity>
{
    public override void Configure(EntityTypeBuilder<RoomParticipantEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(TableNames.RoomParticipants, SchemaNames.AppSchema);

        // Properties
        builder.Property(e => e.RoomId)
            .IsRequired(true);
        builder.Property(e => e.UserId)
            .IsRequired(true);
        builder.Property(e => e.WillParticipate)
            .IsRequired(true)
            .HasConversion<short>();
        builder.Property(e => e.Role)
            .IsRequired(true)
            .HasConversion<short>();
        
        // Relationships
        builder.HasOne(e => e.User)
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}