using Domain.Entities;
using Infrastructure.Data.Configurations.Common;
using Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class EmptyGameEntityConfiguration : BaseEntityConfiguration<EmptyGameEntity>
{
    public override void Configure(EntityTypeBuilder<EmptyGameEntity> builder)
    {
        base.Configure(builder);
        
        builder.ToTable(TableNames.EmptyGames, SchemaNames.AppSchema);
        
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();
        
        builder.Property(x => x.AppId)
            .IsRequired();
    }
}