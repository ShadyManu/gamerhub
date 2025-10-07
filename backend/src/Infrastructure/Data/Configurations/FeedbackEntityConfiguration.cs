using Application.Commons.Constants;
using Domain.Entities;
using Infrastructure.Data.Configurations.Common;
using Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class FeedbackEntityConfiguration : BaseEntityConfiguration<FeedbackEntity>
{
    public override void Configure(EntityTypeBuilder<FeedbackEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(TableNames.Feedbacks, SchemaNames.AppSchema);

        builder.Property(e => e.Username)
            .IsRequired();
        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(DbConstraint.MaxFeedbackTitleLength);
        builder.Property(e => e.Message)
            .IsRequired()
            .HasMaxLength(DbConstraint.MaxFeedbackMessageLength);
    }
}