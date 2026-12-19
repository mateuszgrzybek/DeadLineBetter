using DeadLineBetter.Application.Abstractions;
using DeadLineBetter.Domain.Entities.Groups;
using DeadLineBetter.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeadLineBetter.Infrastructure.Repositories
{
  internal sealed class GroupRepository(DeadLineBetterDbContext context) : IGroupRepository
  {
    public async Task<Group?> GetByIdAsync(Guid groupId, CancellationToken cancellationToken = default)
    {
      return await GroupsWithAggregate.SingleOrDefaultAsync(group => group.Id == groupId, cancellationToken);
    }

    public async Task<Group?> GetByJoinCodeHashAsync(string codeHash, CancellationToken cancellationToken = default)
    {
      return await GroupsWithAggregate.SingleOrDefaultAsync(group => group.JoinCode.CodeHash == codeHash, cancellationToken);
    }

    public void Add(Group group)
    {
      context.Groups.Add(group);
    }

    public void Remove(Group group)
    {
      context.Groups.Remove(group);
    }

    private IQueryable<Group> GroupsWithAggregate =>
      context.Groups
        .Include(group => group.Memberships)
        .Include(group => group.JoinCode);
  }
}
