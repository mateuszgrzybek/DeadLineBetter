using DeadLineBetter.Domain.Entities.Predictions;
using DeadLineBetter.Domain.Entities.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeadLineBetter.Infrastructure.Data.Configurations
{
  internal sealed class PredictionConfiguration : IEntityTypeConfiguration<Prediction>
  {
    public const string DiscriminatorColumn = "prediction_type";
    public const string MultipleChoiceDiscriminator = "MultipleChoice";
    public const string NumericDiscriminator = "Numeric";

    public void Configure(EntityTypeBuilder<Prediction> builder)
    {
      builder.ToTable("predictions", table => table.HasCheckConstraint(
        "ck_predictions_prediction_matches_type",
        $"({DiscriminatorColumn} = '{NumericDiscriminator}' AND answer_option_id IS NULL AND value IS NOT NULL) OR ({DiscriminatorColumn} = '{MultipleChoiceDiscriminator}' AND answer_option_id IS NOT NULL AND value IS NULL)"));

      builder.HasKey(prediction => prediction.Id);
      builder.Property(prediction => prediction.Id).ValueGeneratedNever();

      builder.HasDiscriminator<string>(DiscriminatorColumn)
        .HasValue<MultipleChoicePrediction>(MultipleChoiceDiscriminator)
        .HasValue<NumericPrediction>(NumericDiscriminator);

      builder.Property(DiscriminatorColumn).HasMaxLength(32);

      builder.HasOne<Question>()
        .WithMany()
        .HasForeignKey(prediction => prediction.QuestionId)
        .OnDelete(DeleteBehavior.Cascade);

      builder.HasIndex(prediction => new { prediction.QuestionId, prediction.UserId }).IsUnique();
    }
  }
}
