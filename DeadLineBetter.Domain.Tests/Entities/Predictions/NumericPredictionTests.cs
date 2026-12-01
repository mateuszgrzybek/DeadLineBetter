using DeadLineBetter.Domain.Entities.Predictions;
using DeadLineBetter.Domain.Entities.Questions;
using Microsoft.Extensions.Time.Testing;

namespace DeadLineBetter.Domain.Tests.Entities.Predictions
{
  public class NumericPredictionTests
  {
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero));
    private readonly Guid _userId = Guid.NewGuid();

    [Fact]
    public void Create_OpenQuestion_PredictionCreated()
    {
      var question = CreateQuestion();

      var prediction = NumericPrediction.Create(question, _userId, 21.5m, _time);

      Assert.Equal(question.Id, prediction.QuestionId);
      Assert.Equal(_userId, prediction.UserId);
      Assert.Equal(21.5m, prediction.Value);
    }

    [Fact]
    public void Create_LockedQuestion_Throws()
    {
      var question = CreateQuestion();
      PassDeadline();

      Assert.Throws<InvalidOperationException>(() => NumericPrediction.Create(question, _userId, 21.5m, _time));
    }

    [Fact]
    public void Create_CancelledQuestion_Throws()
    {
      var question = CreateQuestion();
      question.Cancel(_time);

      Assert.Throws<InvalidOperationException>(() => NumericPrediction.Create(question, _userId, 21.5m, _time));
    }

    [Fact]
    public void Create_EmptyUserId_Throws()
    {
      var question = CreateQuestion();

      Assert.Throws<ArgumentException>(() => NumericPrediction.Create(question, Guid.Empty, 21.5m, _time));
    }

    [Fact]
    public void ChangeAnswer_OpenQuestion_ValueAndUpdatedAtChanged()
    {
      var question = CreateQuestion();
      var prediction = NumericPrediction.Create(question, _userId, 21.5m, _time);
      _time.Advance(TimeSpan.FromHours(1));

      prediction.ChangeAnswer(question, 30m, _time);

      Assert.Equal(30m, prediction.Value);
      Assert.Equal(_time.GetUtcNow(), prediction.UpdatedAtUtc);
    }

    [Fact]
    public void ChangeAnswer_CancelledQuestion_Throws()
    {
      var question = CreateQuestion();
      var prediction = NumericPrediction.Create(question, _userId, 21.5m, _time);
      question.Cancel(_time);

      Assert.Throws<InvalidOperationException>(() => prediction.ChangeAnswer(question, 30m, _time));
    }

    [Fact]
    public void IsCorrect_ResolvedWithNumericallyEqualValue_ReturnsTrue()
    {
      var question = CreateQuestion();
      var prediction = NumericPrediction.Create(question, _userId, 21.5m, _time);
      PassDeadline();

      question.Resolve(21.50m, _time);

      Assert.True(prediction.IsCorrect(question));
    }

    [Fact]
    public void IsCorrect_ResolvedWithDifferentValue_ReturnsFalse()
    {
      var question = CreateQuestion();
      var prediction = NumericPrediction.Create(question, _userId, 21.5m, _time);
      PassDeadline();

      question.Resolve(21.6m, _time);

      Assert.False(prediction.IsCorrect(question));
    }

    [Fact]
    public void IsCorrect_Unresolved_ReturnsFalse()
    {
      var question = CreateQuestion();
      var prediction = NumericPrediction.Create(question, _userId, 21.5m, _time);

      Assert.False(prediction.IsCorrect(question));
    }

    [Fact]
    public void IsCorrect_DifferentQuestion_Throws()
    {
      var question = CreateQuestion();
      var prediction = NumericPrediction.Create(question, _userId, 21.5m, _time);

      Assert.Throws<InvalidOperationException>(() => prediction.IsCorrect(CreateQuestion()));
    }

    private NumericQuestion CreateQuestion()
    {
      return NumericQuestion.Create(Guid.NewGuid(), Guid.NewGuid(), "How many?", _time.GetUtcNow().AddDays(1), _time);
    }

    private void PassDeadline()
    {
      _time.Advance(TimeSpan.FromDays(2));
    }
  }
}
