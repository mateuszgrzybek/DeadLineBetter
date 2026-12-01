using DeadLineBetter.Domain.Entities.Questions;

namespace DeadLineBetter.Domain.Entities.Predictions
{
  public sealed class NumericPrediction : Prediction
  {
    public decimal Value { get; private set; }

    private NumericPrediction() { }

    private NumericPrediction(Guid id, NumericQuestion question, Guid userId, decimal value, TimeProvider timeProvider) : base(id, question, userId, timeProvider)
    {
      Value = value;
    }

    public static NumericPrediction Create(NumericQuestion question, Guid userId, decimal value, TimeProvider timeProvider)
    {
      return new NumericPrediction(Guid.NewGuid(), question, userId, value, timeProvider);
    }

    public void ChangeAnswer(NumericQuestion question, decimal value, TimeProvider timeProvider)
    {
      EnsureCanBeChanged(question, timeProvider);

      Value = value;
      MarkUpdated(timeProvider);
    }

    public bool IsCorrect(NumericQuestion question)
    {
      EnsureBelongsTo(question);

      return question.IsResolved && question.CorrectAnswer == Value;
    }
  }
}
