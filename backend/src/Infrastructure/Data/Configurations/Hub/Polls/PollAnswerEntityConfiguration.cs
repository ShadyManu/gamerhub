using Domain.Entities.Hub.Polls;
using Infrastructure.Data.Configurations.Common;
using Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Hub.Polls;

public class PollAnswerEntityConfiguration : BaseEntityConfiguration<PollAnswerEntity>
{
    public override void Configure(EntityTypeBuilder<PollAnswerEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(TableNames.PollAnswers, SchemaNames.AppSchema);

        // Properties
        builder.Property(p => p.PollOptionId)
            .IsRequired();
        builder.Property(p => p.UserId)
            .IsRequired();
        
        // Relationships
        builder.HasOne(e => e.User)
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}