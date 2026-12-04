using DeadLineBetter.Domain.Entities.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeadLineBetter.Infrastructure.Data.Configurations
{
  internal sealed class MultipleChoiceQuestionConfiguration : IEntityTypeConfiguration<MultipleChoiceQuestion>
  {
    public void Configure(EntityTypeBuilder<MultipleChoiceQuestion> builder)
    {
      builder.HasMany(question => question.AnswerOptions)
        .WithOne()
        .HasForeignKey(answerOption => answerOption.QuestionId)
        .OnDelete(DeleteBehavior.Cascade);

      builder.Navigation(question => question.AnswerOptions).UsePropertyAccessMode(PropertyAccessMode.Field);

      builder.HasOne<AnswerOption>()
        .WithMany()
        .HasForeignKey(question => new { question.CorrectAnswerOptionId, question.Id })
        .HasPrincipalKey(answerOption => new { answerOption.Id, answerOption.QuestionId })
        .OnDelete(DeleteBehavior.NoAction);
    }
  }
}
