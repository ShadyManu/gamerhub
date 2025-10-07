using Domain.Entities.Hub.Sessions;
using Infrastructure.Data.Configurations.Common;
using Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.Hub.Sessions;

public class SessionFileResourceEntityConfiguration : BaseEntityConfiguration<SessionFileResourceEntity>
{
    public override void Configure(EntityTypeBuilder<SessionFileResourceEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(TableNames.SessionFileResources, SchemaNames.AppSchema);

        // Properties
        builder.Property(e => e.SessionId)
            .IsRequired();
        builder.Property(e => e.Name)
            .IsRequired();
        builder.Property(e => e.Type)
            .IsRequired();
        builder.Property(e => e.Url)
            .IsRequired();
    }
}