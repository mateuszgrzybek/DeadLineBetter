using DeadLineBetter.Domain.Entities.Questions;

namespace DeadLineBetter.Domain.Entities.Predictions
{
  public sealed class MultipleChoicePrediction : Prediction
  {
    public Guid AnswerOptionId { get; private set; }

    private MultipleChoicePrediction() { }

    private MultipleChoicePrediction(Guid id, MultipleChoiceQuestion question, Guid userId, Guid answerOptionId, TimeProvider timeProvider) : base(id, question, userId, timeProvider)
    {
      AnswerOptionId = ValidateAnswerOption(question, answerOptionId);
    }

    public static MultipleChoicePrediction Create(MultipleChoiceQuestion question, Guid userId, Guid answerOptionId, TimeProvider timeProvider)
    {
      return new MultipleChoicePrediction(Guid.NewGuid(), question, userId, answerOptionId, timeProvider);
    }

    public void ChangeAnswer(MultipleChoiceQuestion question, Guid answerOptionId, TimeProvider timeProvider)
    {
      EnsureCanBeChanged(question, timeProvider);

      AnswerOptionId = ValidateAnswerOption(question, answerOptionId);
      MarkUpdated(timeProvider);
    }

    public bool IsCorrect(MultipleChoiceQuestion question)
    {
      EnsureBelongsTo(question);

      return question.IsResolved && question.CorrectAnswerOptionId == AnswerOptionId;
    }

    private static Guid ValidateAnswerOption(MultipleChoiceQuestion question, Guid answerOptionId)
    {
      if (answerOptionId == Guid.Empty)
      {
        throw new ArgumentException("The ID of the predicted answer option cannot be empty.", nameof(answerOptionId));
      }

      if (!question.AnswerOptions.Any(answerOption => answerOption.Id == answerOptionId))
      {
        throw new InvalidOperationException("The predicted answer option does not belong to this question.");
      }

      return answerOptionId;
    }
  }
}
