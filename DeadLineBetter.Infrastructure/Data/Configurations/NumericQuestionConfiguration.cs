using DeadLineBetter.Domain.Entities.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeadLineBetter.Infrastructure.Data.Configurations
{
  internal sealed class NumericQuestionConfiguration : IEntityTypeConfiguration<NumericQuestion>
  {
    public void Configure(EntityTypeBuilder<NumericQuestion> builder)
    {
      builder.Property(question => question.CorrectAnswer).HasColumnType("numeric");
    }
  }
}
