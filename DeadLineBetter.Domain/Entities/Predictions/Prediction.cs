using DeadLineBetter.Domain.Entities.Questions;
using DeadLineBetter.Domain.Enums;

namespace DeadLineBetter.Domain.Entities.Predictions
{
  public abstract class Prediction
  {
    public Guid Id { get; private set; }
    public Guid QuestionId { get; private set; }
    public Guid UserId { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    protected Prediction() { }

    internal Prediction(Guid id, Question question, Guid userId, TimeProvider timeProvider)
    {
      if (id == Guid.Empty)
      {
        throw new ArgumentException("Prediction ID cannot be empty.", nameof(id));
      }

      ArgumentNullException.ThrowIfNull(question);

      if (userId == Guid.Empty)
      {
        throw new ArgumentException("User ID cannot be empty.", nameof(userId));
      }

      ArgumentNullException.ThrowIfNull(timeProvider);

      EnsureQuestionAcceptsPredictions(question, timeProvider);

      var utcNow = timeProvider.GetUtcNow();

      Id = id;
      QuestionId = question.Id;
      UserId = userId;
      CreatedAtUtc = utcNow;
      UpdatedAtUtc = utcNow;
    }

    protected void EnsureCanBeChanged(Question question, TimeProvider timeProvider)
    {
      ArgumentNullException.ThrowIfNull(timeProvider);

      EnsureBelongsTo(question);
      EnsureQuestionAcceptsPredictions(question, timeProvider);
    }

    protected void EnsureBelongsTo(Question question)
    {
      ArgumentNullException.ThrowIfNull(question);

      if (question.Id != QuestionId)
      {
        throw new InvalidOperationException("The provided question does not match the question of this prediction.");
      }
    }

    protected void MarkUpdated(TimeProvider timeProvider)
    {
      UpdatedAtUtc = timeProvider.GetUtcNow();
    }

    private static void EnsureQuestionAcceptsPredictions(Question question, TimeProvider timeProvider)
    {
      var state = question.GetState(timeProvider);

      if (state == QuestionState.Cancelled)
      {
        throw new InvalidOperationException("Cancelled questions do not accept predictions.");
      }

      if (state != QuestionState.Open)
      {
        throw new InvalidOperationException("Predictions cannot be made or changed after the question's deadline.");
      }
    }
  }
}
