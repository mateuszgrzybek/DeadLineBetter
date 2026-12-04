using DeadLineBetter.Domain.Entities.Groups;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeadLineBetter.Infrastructure.Data.Configurations
{
  internal sealed class GroupConfiguration : IEntityTypeConfiguration<Group>
  {
    public void Configure(EntityTypeBuilder<Group> builder)
    {
      builder.ToTable("groups");

      builder.HasKey(group => group.Id);
      builder.Property(group => group.Id).ValueGeneratedNever();

      builder.Property(group => group.Name)
        .HasMaxLength(Group.MaxNameLength)
        .IsRequired();

      builder.HasMany(group => group.Memberships)
        .WithOne()
        .HasForeignKey(membership => membership.GroupId)
        .OnDelete(DeleteBehavior.Cascade);

      builder.Navigation(group => group.Memberships).UsePropertyAccessMode(PropertyAccessMode.Field);

      builder.HasOne(group => group.JoinCode)
        .WithOne()
        .HasForeignKey<GroupJoinCode>(joinCode => joinCode.GroupId)
        .OnDelete(DeleteBehavior.Cascade);

      builder.Navigation(group => group.JoinCode).IsRequired();
    }
  }
}
