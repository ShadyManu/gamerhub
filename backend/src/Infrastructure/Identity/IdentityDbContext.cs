using Infrastructure.Identity.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity;

public class IdentityDbContext(DbContextOptions<IdentityDbContext> options)
    : DbContext(options)
{
    public virtual DbSet<UserModel> UserEntities { get; init; }
    public virtual DbSet<RealmModel> RealmEntities { get; init; }
}