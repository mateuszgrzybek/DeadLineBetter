using DeadLineBetter.Application.Abstractions;
using DeadLineBetter.Domain.Entities.Groups;
using DeadLineBetter.Domain.Entities.Predictions;
using DeadLineBetter.Domain.Entities.Questions;
using Microsoft.EntityFrameworkCore;

namespace DeadLineBetter.Infrastructure.Data
{
  public sealed class DeadLineBetterDbContext(DbContextOptions<DeadLineBetterDbContext> options) : DbContext(options), IUnitOfWork
  {
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Prediction> Predictions => Set<Prediction>();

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
