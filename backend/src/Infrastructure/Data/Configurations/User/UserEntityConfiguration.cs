using Application.Commons.Constants;
using Domain.Entities.User;
using Domain.Enums;
using Infrastructure.Data.Configurations.Common;
using Infrastructure.Data.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations.User;

public class UserEntityConfiguration : BaseEntityConfiguration<UserEntity>
{
    public override void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        base.Configure(builder);
        
        builder.ToTable(TableNames.Users, SchemaNames.AppSchema);

        // Properties
        builder.Property(e => e.Username)
            .IsRequired()
            .HasMaxLength(DbConstraint.MaxUsernameLength);
        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(DbConstraint.MaxEmailLength);
        builder.Property(e => e.EmailVerified)
            .IsRequired()
            .HasMaxLength(DbConstraint.MaxEmailLength);
        builder.Property(e => e.FirstName)
            .IsRequired()
            .HasMaxLength(DbConstraint.MaxFirstNameLength);
        builder.Property(e => e.LastName)
            .IsRequired()
            .HasMaxLength(DbConstraint.MaxLastNameLength);
        builder.Property(e => e.AppLanguage)
            .IsRequired()
            .HasConversion<short>();
        
        // Relationships
        builder.HasMany(e => e.FileResources)
            .WithOne()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}