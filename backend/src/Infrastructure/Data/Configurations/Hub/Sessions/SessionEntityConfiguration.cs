using Application.Commons.Constants;
using Domain.Entities.Hub.Sessions;
using Infrastructure.Data.Configurations.Common;
using Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Hub.Sessions;

public class SessionEntityConfiguration : BaseEntityConfiguration<SessionEntity>
{
    public override void Configure(EntityTypeBuilder<SessionEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(TableNames.Sessions, SchemaNames.AppSchema);

        // Relationships
        builder.HasMany(e => e.Participants)
            .WithOne()
            .HasForeignKey(e => e.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(e => e.FileResources)
            .WithOne()
            .HasForeignKey(e => e.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(e => e.Polls)
            .WithOne()
            .HasForeignKey(e => e.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Properties
        builder.Property(e => e.RoomId)
            .IsRequired(true);
        builder.Property(e => e.Name)
            .IsRequired(true)
            .HasMaxLength(DbConstraint.MaxSessionNameLength);
        builder.Property(e => e.StartDate)
            .IsRequired(false);
        builder.Property(e => e.EndDate)
            .IsRequired(false);
    }
}