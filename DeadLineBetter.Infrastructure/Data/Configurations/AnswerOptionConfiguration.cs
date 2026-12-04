using DeadLineBetter.Domain.Entities.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeadLineBetter.Infrastructure.Data.Configurations
{
  internal sealed class AnswerOptionConfiguration : IEntityTypeConfiguration<AnswerOption>
  {
    public void Configure(EntityTypeBuilder<AnswerOption> builder)
    {
      builder.ToTable("answer_options");

      builder.HasKey(answerOption => answerOption.Id);
      builder.Property(answerOption => answerOption.Id).ValueGeneratedNever();

      builder.HasAlternateKey(answerOption => new { answerOption.Id, answerOption.QuestionId });

      builder.Property(answerOption => answerOption.Text)
        .HasMaxLength(AnswerOption.MaxTextLength)
        .IsRequired();
    }
  }
}
