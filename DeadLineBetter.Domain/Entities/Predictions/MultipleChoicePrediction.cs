using DeadLineBetter.Domain.Entities.Questions;
using DeadLineBetter.Domain.Enums;

namespace DeadLineBetter.Domain.Entities.Predictions
{
  public sealed class MultipleChoicePrediction : Prediction
  {
    public Guid AnswerOptionId { get; private set; }

    private MultipleChoicePrediction() { }

    private MultipleChoicePrediction(Guid id, MultipleChoiceQuestion question, Guid userId, Guid answerOptionId) : base(id, question, userId)
    {
      AnswerOptionId = ValidateAnswerOption(question, answerOptionId);
    }

    public static MultipleChoicePrediction Create(MultipleChoiceQuestion question, Guid userId, Guid answerOptionId)
    {
      return new MultipleChoicePrediction(Guid.NewGuid(), question, userId, answerOptionId);
    }

    public void ChangeAnswer(MultipleChoiceQuestion question, Guid answerOptionId)
    {
      EnsureCanBeChanged(question);

      AnswerOptionId = ValidateAnswerOption(question, answerOptionId);
      MarkUpdated();
    }

    public bool IsCorrect(MultipleChoiceQuestion question)
    {
      EnsureBelongsTo(question);

      return question.State == QuestionState.Resolved && question.CorrectAnswerOptionId == AnswerOptionId;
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
