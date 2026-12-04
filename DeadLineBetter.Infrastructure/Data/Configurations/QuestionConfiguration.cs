using DeadLineBetter.Domain.Entities.Groups;
using DeadLineBetter.Domain.Entities.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeadLineBetter.Infrastructure.Data.Configurations
{
  internal sealed class QuestionConfiguration : IEntityTypeConfiguration<Question>
  {
    public const string DiscriminatorColumn = "question_type";
    public const string MultipleChoiceDiscriminator = "MultipleChoice";
    public const string NumericDiscriminator = "Numeric";

    public void Configure(EntityTypeBuilder<Question> builder)
    {
      builder.ToTable("questions", table => table.HasCheckConstraint(
        "ck_questions_correct_answer_matches_type",
        $"({DiscriminatorColumn} = '{NumericDiscriminator}' AND correct_answer_option_id IS NULL) OR ({DiscriminatorColumn} = '{MultipleChoiceDiscriminator}' AND correct_answer IS NULL)"));

      builder.HasKey(question => question.Id);
      builder.Property(question => question.Id).ValueGeneratedNever();

      builder.HasDiscriminator<string>(DiscriminatorColumn)
        .HasValue<MultipleChoiceQuestion>(MultipleChoiceDiscriminator)
        .HasValue<NumericQuestion>(NumericDiscriminator);

      builder.Property(DiscriminatorColumn).HasMaxLength(32);

      builder.Property(question => question.QuestionText)
        .HasMaxLength(Question.MaxQuestionTextLength)
        .IsRequired();

      builder.HasOne<Group>()
        .WithMany()
        .HasForeignKey(question => question.GroupId)
        .OnDelete(DeleteBehavior.Cascade);
    }
  }
}
