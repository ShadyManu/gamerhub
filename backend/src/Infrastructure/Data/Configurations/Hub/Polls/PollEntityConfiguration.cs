using Application.Commons.Constants;
using Domain.Entities.Hub.Polls;
using Infrastructure.Data.Configurations.Common;
using Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Hub.Polls;

public class PollEntityConfiguration : BaseEntityConfiguration<PollEntity>
{
    public override void Configure(EntityTypeBuilder<PollEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(TableNames.Polls, SchemaNames.AppSchema);

        // Relationships
        builder.HasMany(p => p.Options)
            .WithOne()
            .HasForeignKey(o => o.PollId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Properties
        builder.Property(p => p.SessionId)
            .IsRequired();
        builder.Property(p => p.Question)
            .IsRequired()
            .HasMaxLength(DbConstraint.MaxPollQuestionLength);
        builder.Property(p => p.CanUsersAddOptions)
            .IsRequired();
        builder.Property(p => p.CanUsersVoteMultipleOptions)
            .IsRequired();
        builder.Property(p => p.EndDate)
            .IsRequired(false);
    }
}