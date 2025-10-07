using Domain.Entities;
using Infrastructure.Data.Configurations.Common;
using Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class GameEntityConfiguration : BaseEntityConfiguration<GameEntity>
{
    public override void Configure(EntityTypeBuilder<GameEntity> builder)
    {
        base.Configure(builder);
        
        builder.ToTable(TableNames.Games, SchemaNames.AppSchema);
        
        // Add Index to Name
        builder.HasIndex(x => x.Name)
            .HasDatabaseName("IX_Games_Name");
        
        builder.Property(x => x.AppId)
            .IsRequired();
        builder.Property(x => x.Name)
            .IsRequired();
        builder.Property(x => x.SmallDescription)
            .IsRequired();
        builder.Property(x => x.Description)
            .IsRequired();
        builder.Property(x => x.ImageUrl)
            .IsRequired();
        builder.Property(x => x.OfficialWebsite)
            .IsRequired(false);
        builder.Property(x => x.Developers)
            .IsRequired();
        builder.Property(x => x.Publishers)
            .IsRequired();
        builder.Property(x => x.ReleaseDate)
            .IsRequired(false);
        builder.Property(x => x.IsComingSoon)
            .IsRequired(false);
    }
}