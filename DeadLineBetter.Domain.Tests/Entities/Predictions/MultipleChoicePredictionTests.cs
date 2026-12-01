using DeadLineBetter.Domain.Entities.Predictions;
using DeadLineBetter.Domain.Entities.Questions;
using Microsoft.Extensions.Time.Testing;

namespace DeadLineBetter.Domain.Tests.Entities.Predictions
{
  public class MultipleChoicePredictionTests
  {
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero));
    private readonly Guid _userId = Guid.NewGuid();

    [Fact]
    public void Create_OpenQuestion_PredictionCreated()
    {
      var question = CreateQuestion();
      var option = question.AnswerOptions.First();

      var prediction = MultipleChoicePrediction.Create(question, _userId, option.Id, _time);

      Assert.Equal(question.Id, prediction.QuestionId);
      Assert.Equal(_userId, prediction.UserId);
      Assert.Equal(option.Id, prediction.AnswerOptionId);
      Assert.Equal(_time.GetUtcNow(), prediction.CreatedAtUtc);
      Assert.Equal(prediction.CreatedAtUtc, prediction.UpdatedAtUtc);
    }

    [Fact]
    public void Create_OptionOfAnotherQuestion_Throws()
    {
      var question = CreateQuestion();
      var otherQuestion = CreateQuestion();

      Assert.Throws<InvalidOperationException>(() => MultipleChoicePrediction.Create(question, _userId, otherQuestion.AnswerOptions.First().Id, _time));
    }

    [Fact]
    public void Create_LockedQuestion_Throws()
    {
      var question = CreateQuestion();
      PassDeadline();

      Assert.Throws<InvalidOperationException>(() => MultipleChoicePrediction.Create(question, _userId, question.AnswerOptions.First().Id, _time));
    }

    [Fact]
    public void Create_CancelledQuestion_Throws()
    {
      var question = CreateQuestion();
      question.Cancel(_time);

      Assert.Throws<InvalidOperationException>(() => MultipleChoicePrediction.Create(question, _userId, question.AnswerOptions.First().Id, _time));
    }

    [Fact]
    public void ChangeAnswer_OpenQuestion_AnswerAndUpdatedAtChanged()
    {
      var question = CreateQuestion();
      var prediction = MultipleChoicePrediction.Create(question, _userId, question.AnswerOptions.First().Id, _time);
      var newOption = question.AnswerOptions.Last();
      _time.Advance(TimeSpan.FromHours(1));

      prediction.ChangeAnswer(question, newOption.Id, _time);

      Assert.Equal(newOption.Id, prediction.AnswerOptionId);
      Assert.Equal(_time.GetUtcNow(), prediction.UpdatedAtUtc);
      Assert.NotEqual(prediction.CreatedAtUtc, prediction.UpdatedAtUtc);
    }

    [Fact]
    public void ChangeAnswer_DifferentQuestion_Throws()
    {
      var question = CreateQuestion();
      var otherQuestion = CreateQuestion();
      var prediction = MultipleChoicePrediction.Create(question, _userId, question.AnswerOptions.First().Id, _time);

      Assert.Throws<InvalidOperationException>(() => prediction.ChangeAnswer(otherQuestion, otherQuestion.AnswerOptions.First().Id, _time));
    }

    [Fact]
    public void ChangeAnswer_AfterDeadline_Throws()
    {
      var question = CreateQuestion();
      var prediction = MultipleChoicePrediction.Create(question, _userId, question.AnswerOptions.First().Id, _time);
      PassDeadline();

      Assert.Throws<InvalidOperationException>(() => prediction.ChangeAnswer(question, question.AnswerOptions.Last().Id, _time));
    }

    [Fact]
    public void IsCorrect_ResolvedWithPredictedOption_ReturnsTrue()
    {
      var question = CreateQuestion();
      var option = question.AnswerOptions.First();
      var prediction = MultipleChoicePrediction.Create(question, _userId, option.Id, _time);
      PassDeadline();

      question.Resolve(option.Id, _time);

      Assert.True(prediction.IsCorrect(question));
    }

    [Fact]
    public void IsCorrect_ResolvedWithOtherOption_ReturnsFalse()
    {
      var question = CreateQuestion();
      var prediction = MultipleChoicePrediction.Create(question, _userId, question.AnswerOptions.First().Id, _time);
      PassDeadline();

      question.Resolve(question.AnswerOptions.Last().Id, _time);

      Assert.False(prediction.IsCorrect(question));
    }

    [Fact]
    public void IsCorrect_Unresolved_ReturnsFalse()
    {
      var question = CreateQuestion();
      var prediction = MultipleChoicePrediction.Create(question, _userId, question.AnswerOptions.First().Id, _time);
      PassDeadline();

      Assert.False(prediction.IsCorrect(question));
    }

    [Fact]
    public void IsCorrect_CorrectedAnswer_ReflectsCurrentAnswer()
    {
      var question = CreateQuestion();
      var option = question.AnswerOptions.First();
      var prediction = MultipleChoicePrediction.Create(question, _userId, option.Id, _time);
      PassDeadline();
      question.Resolve(question.AnswerOptions.Last().Id, _time);

      question.Resolve(option.Id, _time);

      Assert.True(prediction.IsCorrect(question));
    }

    private MultipleChoiceQuestion CreateQuestion()
    {
      return MultipleChoiceQuestion.Create(Guid.NewGuid(), Guid.NewGuid(), "Will it rain?", _time.GetUtcNow().AddDays(1), ["Yes", "No"], _time);
    }

    private void PassDeadline()
    {
      _time.Advance(TimeSpan.FromDays(2));
    }
  }
}
