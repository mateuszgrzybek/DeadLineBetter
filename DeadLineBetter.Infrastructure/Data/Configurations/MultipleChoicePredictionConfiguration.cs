using DeadLineBetter.Domain.Entities.Predictions;
using DeadLineBetter.Domain.Entities.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeadLineBetter.Infrastructure.Data.Configurations
{
  internal sealed class MultipleChoicePredictionConfiguration : IEntityTypeConfiguration<MultipleChoicePrediction>
  {
    public void Configure(EntityTypeBuilder<MultipleChoicePrediction> builder)
    {
      builder.HasOne<AnswerOption>()
        .WithMany()
        .HasForeignKey(prediction => new { prediction.AnswerOptionId, prediction.QuestionId })
        .HasPrincipalKey(answerOption => new { answerOption.Id, answerOption.QuestionId })
        .OnDelete(DeleteBehavior.NoAction);
    }
  }
}
