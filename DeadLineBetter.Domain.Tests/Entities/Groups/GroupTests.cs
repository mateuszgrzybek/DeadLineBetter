using DeadLineBetter.Domain.Entities.Groups;
using DeadLineBetter.Domain.Enums;
using Microsoft.Extensions.Time.Testing;

namespace DeadLineBetter.Domain.Tests.Entities.Groups
{
  public class GroupTests
  {
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero));
    private readonly Guid _organizerId = Guid.NewGuid();

    [Fact]
    public void Create_ValidInput_CreatorIsSoleOrganizerAndJoinCodeIsSet()
    {
      var group = CreateGroup();

      var membership = Assert.Single(group.Memberships);
      Assert.Equal(_organizerId, membership.UserId);
      Assert.Equal(GroupRole.Organizer, membership.Role);
      Assert.Equal(group.Id, group.JoinCode.GroupId);
      Assert.Equal("hash", group.JoinCode.CodeHash);
      Assert.Equal(_time.GetUtcNow(), group.JoinCode.CreatedAtUtc);
    }

    [Fact]
    public void Create_NameWithSurroundingWhitespace_NameIsTrimmed()
    {
      var group = Group.Create("  Friends  ", _organizerId, "hash", "encrypted", _time);

      Assert.Equal("Friends", group.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyName_Throws(string name)
    {
      Assert.Throws<ArgumentException>(() => Group.Create(name, _organizerId, "hash", "encrypted", _time));
    }

    [Fact]
    public void Create_NameLongerThan100Characters_Throws()
    {
      Assert.Throws<ArgumentException>(() => Group.Create(new string('a', 101), _organizerId, "hash", "encrypted", _time));
    }

    [Fact]
    public void RegenerateJoinCode_ReplacesCodeAndResetsCreatedAt()
    {
      var group = CreateGroup();
      _time.Advance(TimeSpan.FromDays(1));

      group.RegenerateJoinCode("new-hash", "new-encrypted", _time);

      Assert.Equal("new-hash", group.JoinCode.CodeHash);
      Assert.Equal("new-encrypted", group.JoinCode.EncryptedCode);
      Assert.Equal(_time.GetUtcNow(), group.JoinCode.CreatedAtUtc);
    }

    [Fact]
    public void AddMember_NewUser_AddedAsMember()
    {
      var group = CreateGroup();
      var memberId = Guid.NewGuid();

      group.AddMember(memberId);

      Assert.Contains(group.Memberships, membership => membership.UserId == memberId && membership.Role == GroupRole.Member);
    }

    [Fact]
    public void AddMember_ExistingMember_Throws()
    {
      var group = CreateGroup();

      Assert.Throws<InvalidOperationException>(() => group.AddMember(_organizerId));
    }

    [Fact]
    public void RemoveMember_OrdinaryMember_Removed()
    {
      var group = CreateGroup();
      var memberId = Guid.NewGuid();
      group.AddMember(memberId);

      group.RemoveMember(memberId);

      Assert.DoesNotContain(group.Memberships, membership => membership.UserId == memberId);
    }

    [Fact]
    public void RemoveMember_Organizer_Throws()
    {
      var group = CreateGroup();

      Assert.Throws<InvalidOperationException>(() => group.RemoveMember(_organizerId));
    }

    [Fact]
    public void TransferOrganizerRole_ToMember_SwapsRoles()
    {
      var group = CreateGroup();
      var memberId = Guid.NewGuid();
      group.AddMember(memberId);

      group.TransferOrganizerRole(_organizerId, memberId);

      Assert.Equal(GroupRole.Member, group.Memberships.Single(membership => membership.UserId == _organizerId).Role);
      Assert.Equal(GroupRole.Organizer, group.Memberships.Single(membership => membership.UserId == memberId).Role);
    }

    [Fact]
    public void TransferOrganizerRole_FromNonOrganizer_Throws()
    {
      var group = CreateGroup();
      var memberId = Guid.NewGuid();
      group.AddMember(memberId);

      Assert.Throws<InvalidOperationException>(() => group.TransferOrganizerRole(memberId, _organizerId));
    }

    [Fact]
    public void Leave_OrdinaryMember_MemberLeft()
    {
      var group = CreateGroup();
      var memberId = Guid.NewGuid();
      group.AddMember(memberId);

      var result = group.Leave(memberId);

      Assert.Equal(GroupLeaveResult.MemberLeft, result);
      Assert.DoesNotContain(group.Memberships, membership => membership.UserId == memberId);
    }

    [Fact]
    public void Leave_OrganizerWithOtherMembers_Throws()
    {
      var group = CreateGroup();
      group.AddMember(Guid.NewGuid());

      Assert.Throws<InvalidOperationException>(() => group.Leave(_organizerId));
    }

    [Fact]
    public void Leave_LastMemberWithoutConfirmation_Throws()
    {
      var group = CreateGroup();

      Assert.Throws<InvalidOperationException>(() => group.Leave(_organizerId));
    }

    [Fact]
    public void Leave_LastMemberWithConfirmation_GroupMustBeDeleted()
    {
      var group = CreateGroup();

      var result = group.Leave(_organizerId, confirmGroupDeletion: true);

      Assert.Equal(GroupLeaveResult.GroupMustBeDeleted, result);
    }

    [Fact]
    public void Leave_NonMember_Throws()
    {
      var group = CreateGroup();

      Assert.Throws<InvalidOperationException>(() => group.Leave(Guid.NewGuid()));
    }

    private Group CreateGroup()
    {
      return Group.Create("Friends", _organizerId, "hash", "encrypted", _time);
    }
  }
}
