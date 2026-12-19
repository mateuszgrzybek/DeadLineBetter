using DeadLineBetter.Domain.Entities.Groups;

namespace DeadLineBetter.Application.Abstractions
{
  public interface IGroupRepository
  {
    Task<Group?> GetByIdAsync(Guid groupId, CancellationToken cancellationToken = default);
    Task<Group?> GetByJoinCodeHashAsync(string codeHash, CancellationToken cancellationToken = default);
    void Add(Group group);
    void Remove(Group group);
  }
}
