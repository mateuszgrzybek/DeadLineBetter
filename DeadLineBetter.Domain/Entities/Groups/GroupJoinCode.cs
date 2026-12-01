namespace DeadLineBetter.Domain.Entities.Groups
{
  public sealed class GroupJoinCode
  {
    public Guid GroupId { get; private set; }
    public string CodeHash { get; private set; } = string.Empty;
    public string EncryptedCode { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; private set; }

    private GroupJoinCode() { }

    internal GroupJoinCode(Guid groupId, string codeHash, string encryptedCode, TimeProvider timeProvider)
    {
      if (groupId == Guid.Empty)
      {
        throw new ArgumentException("Group ID cannot be empty", nameof(groupId));
      }

      ArgumentException.ThrowIfNullOrWhiteSpace(codeHash);
      ArgumentException.ThrowIfNullOrWhiteSpace(encryptedCode);
      ArgumentNullException.ThrowIfNull(timeProvider);

      GroupId = groupId;
      CodeHash = codeHash;
      EncryptedCode = encryptedCode;
      CreatedAtUtc = timeProvider.GetUtcNow();
    }

    internal void UpdateJoinCode(string codeHash, string encryptedCode, TimeProvider timeProvider)
    {
      ArgumentException.ThrowIfNullOrWhiteSpace(codeHash);
      ArgumentException.ThrowIfNullOrWhiteSpace(encryptedCode);
      ArgumentNullException.ThrowIfNull(timeProvider);

      CodeHash = codeHash;
      EncryptedCode = encryptedCode;
      CreatedAtUtc = timeProvider.GetUtcNow();
    }
  }
}
