using Domain.Entities.User;
using Infrastructure.Data.Configurations.Common;
using Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.User;

public class UserFileResourceEntityConfiguration : BaseEntityConfiguration<UserFileResourceEntity>
{
    public override void Configure(EntityTypeBuilder<UserFileResourceEntity> builder)
    {
        base.Configure(builder);

        builder.ToTable(TableNames.UserFileResources, SchemaNames.AppSchema);

        // Properties
        builder.Property(e => e.UserId)
            .IsRequired();
        builder.Property(e => e.Name)
            .IsRequired();
        builder.Property(e => e.Type)
            .IsRequired();
        builder.Property(e => e.Url)
            .IsRequired();
    }
}