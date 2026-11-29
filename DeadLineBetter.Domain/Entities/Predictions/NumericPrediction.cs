using DeadLineBetter.Domain.Entities.Questions;
using DeadLineBetter.Domain.Enums;

namespace DeadLineBetter.Domain.Entities.Predictions
{
  public sealed class NumericPrediction : Prediction
  {
    public decimal Value { get; private set; }

    private NumericPrediction() { }

    private NumericPrediction(Guid id, NumericQuestion question, Guid userId, decimal value) : base(id, question, userId)
    {
      Value = value;
    }

    public static NumericPrediction Create(NumericQuestion question, Guid userId, decimal value)
    {
      return new NumericPrediction(Guid.NewGuid(), question, userId, value);
    }

    public void ChangeAnswer(NumericQuestion question, decimal value)
    {
      EnsureCanBeChanged(question);

      Value = value;
      MarkUpdated();
    }

    public bool IsCorrect(NumericQuestion question)
    {
      EnsureBelongsTo(question);

      return question.State == QuestionState.Resolved && question.CorrectAnswer == Value;
    }
  }
}
