using DeadLineBetter.Application.Abstractions;
using DeadLineBetter.Domain.Entities.Groups;
using Microsoft.EntityFrameworkCore;

namespace DeadLineBetter.Infrastructure.Data
{
  public sealed class DeadLineBetterDbContext(DbContextOptions<DeadLineBetterDbContext> options) : DbContext(options), IUnitOfWork
  {
    public DbSet<Group> Groups => Set<Group>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
      optionsBuilder.UseSnakeCaseNamingConvention();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.ApplyConfigurationsFromAssembly(typeof(DeadLineBetterDbContext).Assembly);
    }
  }
}
