using DeadLineBetter.Domain.Entities.Groups;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeadLineBetter.Infrastructure.Data.Configurations
{
  internal sealed class GroupJoinCodeConfiguration : IEntityTypeConfiguration<GroupJoinCode>
  {
    public void Configure(EntityTypeBuilder<GroupJoinCode> builder)
    {
      builder.ToTable("group_join_codes");

      builder.HasKey(joinCode => joinCode.GroupId);
      builder.Property(joinCode => joinCode.GroupId).ValueGeneratedNever();

      builder.Property(joinCode => joinCode.CodeHash).IsRequired();
      builder.Property(joinCode => joinCode.EncryptedCode).IsRequired();

      builder.HasIndex(joinCode => joinCode.CodeHash).IsUnique();
    }
  }
}
