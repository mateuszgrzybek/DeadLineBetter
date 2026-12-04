using DeadLineBetter.Domain.Entities.Groups;
using DeadLineBetter.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeadLineBetter.Infrastructure.Data.Configurations
{
  internal sealed class GroupMembershipConfiguration : IEntityTypeConfiguration<GroupMembership>
  {
    public void Configure(EntityTypeBuilder<GroupMembership> builder)
    {
      builder.ToTable("group_memberships");

      builder.HasKey(membership => new { membership.GroupId, membership.UserId });

      builder.Property(membership => membership.Role).HasConversion<int>();

      builder.HasIndex(membership => membership.GroupId)
        .IsUnique()
        .HasFilter($"role = {(int)GroupRole.Organizer}")
        .HasDatabaseName("ix_group_memberships_single_organizer");

      builder.HasIndex(membership => membership.UserId);
    }
  }
}
