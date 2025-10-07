using Domain.Entities.Hub.Polls;
using Infrastructure.Data.Configurations.Common;
using Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Hub.Polls;

public class PollOptionEntityConfiguration : BaseEntityConfiguration<PollOptionEntity>
{
    public override void Configure(EntityTypeBuilder<PollOptionEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(TableNames.PollOptions, SchemaNames.AppSchema);
        
        // Relationships
        builder.HasMany(p => p.Answers)
            .WithOne()
            .HasForeignKey(a => a.PollOptionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Properties
        builder.Property(x => x.PollId)
            .IsRequired();
        builder.Property(e => e.Option)
            .IsRequired();
        builder.Property(e => e.Rank)
            .IsRequired();
    }
}