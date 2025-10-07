using Domain.Entities.Hub.Sessions;
using Domain.Enums;
using Infrastructure.Data.Configurations.Common;
using Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Hub.Sessions;

public class SessionParticipantEntityConfiguration : BaseEntityConfiguration<SessionParticipantEntity>
{
    public override void Configure(EntityTypeBuilder<SessionParticipantEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(TableNames.SessionParticipants, SchemaNames.AppSchema);

        // Relationships
        builder.Property(e => e.SessionId)
            .IsRequired();
        builder.Property(e => e.UserId)
            .IsRequired();
        builder.Property(e => e.WillParticipate)
            .IsRequired()
            .HasConversion<short>();
        builder.Property(e => e.Role)
            .IsRequired()
            .HasConversion<short>();
        
        // Relationships
        builder.HasOne(e => e.User)
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}