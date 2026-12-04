using DeadLineBetter.Domain.Entities.Questions;
using DeadLineBetter.Domain.Enums;
using Microsoft.Extensions.Time.Testing;

namespace DeadLineBetter.Domain.Tests.Entities.Questions
{
  public class NumericQuestionTests
  {
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero));

    [Fact]
    public void Create_ValidInput_SetsPropertiesAndIsOpen()
    {
      var groupId = Guid.NewGuid();
      var creatorId = Guid.NewGuid();
      var deadline = _time.GetUtcNow().AddDays(1);

      var question = NumericQuestion.Create(groupId, creatorId, "  How many?  ", deadline, _time);

      Assert.Equal(groupId, question.GroupId);
      Assert.Equal(creatorId, question.CreatorUserId);
      Assert.Equal("How many?", question.QuestionText);
      Assert.Equal(deadline, question.DeadlineInUtc);
      Assert.Equal(_time.GetUtcNow(), question.CreatedAtUtc);
      Assert.Equal(QuestionState.Open, question.GetState(_time));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyQuestionText_Throws(string questionText)
    {
      Assert.Throws<ArgumentException>(() => NumericQuestion.Create(Guid.NewGuid(), Guid.NewGuid(), questionText, _time.GetUtcNow().AddDays(1), _time));
    }

    [Fact]
    public void Create_QuestionTextTooLong_Throws()
    {
      var questionText = new string('a', Question.MaxQuestionTextLength + 1);

      Assert.Throws<ArgumentException>(() => NumericQuestion.Create(Guid.NewGuid(), Guid.NewGuid(), questionText, _time.GetUtcNow().AddDays(1), _time));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_DeadlineNotInFuture_Throws(int minutesFromNow)
    {
      var deadline = _time.GetUtcNow().AddMinutes(minutesFromNow);

      Assert.Throws<ArgumentException>(() => NumericQuestion.Create(Guid.NewGuid(), Guid.NewGuid(), "How many?", deadline, _time));
    }

    [Fact]
    public void Create_DeadlineWithOffset_StoredAsUtcInstant()
    {
      var deadline = new DateTimeOffset(2026, 1, 2, 18, 0, 0, TimeSpan.FromHours(1));

      var question = NumericQuestion.Create(Guid.NewGuid(), Guid.NewGuid(), "How many?", deadline, _time);

      Assert.Equal(TimeSpan.Zero, question.DeadlineInUtc.Offset);
      Assert.Equal(new DateTimeOffset(2026, 1, 2, 17, 0, 0, TimeSpan.Zero), question.DeadlineInUtc);
    }

    [Fact]
    public void GetState_AfterDeadline_IsLocked()
    {
      var question = CreateQuestion();

      PassDeadline();

      Assert.Equal(QuestionState.Locked, question.GetState(_time));
    }

    [Fact]
    public void GetState_Cancelled_IsCancelled()
    {
      var question = CreateQuestion();

      question.Cancel(_time);

      Assert.Equal(QuestionState.Cancelled, question.GetState(_time));
      Assert.Equal(_time.GetUtcNow(), question.CancelledAtUtc);
    }

    [Fact]
    public void GetState_Resolved_IsResolved()
    {
      var question = CreateQuestion();
      PassDeadline();

      question.Resolve(21.5m, _time);

      Assert.Equal(QuestionState.Resolved, question.GetState(_time));
    }

    [Fact]
    public void ChangeQuestionText_OpenWithoutPredictions_TextChanged()
    {
      var question = CreateQuestion();

      question.ChangeQuestionText("  New text  ", hasPredictions: false, _time);

      Assert.Equal("New text", question.QuestionText);
    }

    [Fact]
    public void ChangeQuestionText_WithPredictions_Throws()
    {
      var question = CreateQuestion();

      Assert.Throws<InvalidOperationException>(() => question.ChangeQuestionText("New text", hasPredictions: true, _time));
    }

    [Fact]
    public void ChangeQuestionText_AfterDeadline_Throws()
    {
      var question = CreateQuestion();
      PassDeadline();

      Assert.Throws<InvalidOperationException>(() => question.ChangeQuestionText("New text", hasPredictions: false, _time));
    }

    [Fact]
    public void ChangeQuestionText_Cancelled_Throws()
    {
      var question = CreateQuestion();
      question.Cancel(_time);

      Assert.Throws<InvalidOperationException>(() => question.ChangeQuestionText("New text", hasPredictions: false, _time));
    }

    [Fact]
    public void ChangeDeadline_ToFutureDate_DeadlineChanged()
    {
      var question = CreateQuestion();
      var newDeadline = _time.GetUtcNow().AddDays(5);

      question.ChangeDeadline(newDeadline, hasPredictions: false, _time);

      Assert.Equal(newDeadline, question.DeadlineInUtc);
    }

    [Fact]
    public void ChangeDeadline_WithOffset_StoredAsUtcInstant()
    {
      var question = CreateQuestion();
      var newDeadline = new DateTimeOffset(2026, 1, 5, 9, 30, 0, TimeSpan.FromHours(-5));

      question.ChangeDeadline(newDeadline, hasPredictions: false, _time);

      Assert.Equal(TimeSpan.Zero, question.DeadlineInUtc.Offset);
      Assert.Equal(new DateTimeOffset(2026, 1, 5, 14, 30, 0, TimeSpan.Zero), question.DeadlineInUtc);
    }

    [Fact]
    public void ChangeDeadline_ToPastDate_Throws()
    {
      var question = CreateQuestion();

      Assert.Throws<ArgumentException>(() => question.ChangeDeadline(_time.GetUtcNow().AddMinutes(-1), hasPredictions: false, _time));
    }

    [Fact]
    public void EnsureCanBeDeleted_OpenWithoutPredictions_DoesNotThrow()
    {
      var question = CreateQuestion();

      question.EnsureCanBeDeleted(hasPredictions: false, _time);
    }

    [Fact]
    public void EnsureCanBeDeleted_WithPredictions_Throws()
    {
      var question = CreateQuestion();

      Assert.Throws<InvalidOperationException>(() => question.EnsureCanBeDeleted(hasPredictions: true, _time));
    }

    [Fact]
    public void EnsureCanBeDeleted_AfterDeadline_Throws()
    {
      var question = CreateQuestion();
      PassDeadline();

      Assert.Throws<InvalidOperationException>(() => question.EnsureCanBeDeleted(hasPredictions: false, _time));
    }

    [Fact]
    public void Cancel_WhileLocked_Cancelled()
    {
      var question = CreateQuestion();
      PassDeadline();

      question.Cancel(_time);

      Assert.True(question.IsCancelled);
    }

    [Fact]
    public void Cancel_AlreadyCancelled_Throws()
    {
      var question = CreateQuestion();
      question.Cancel(_time);

      Assert.Throws<InvalidOperationException>(() => question.Cancel(_time));
    }

    [Fact]
    public void Cancel_Resolved_Throws()
    {
      var question = CreateQuestion();
      PassDeadline();
      question.Resolve(21.5m, _time);

      Assert.Throws<InvalidOperationException>(() => question.Cancel(_time));
    }

    [Fact]
    public void Resolve_BeforeDeadline_Throws()
    {
      var question = CreateQuestion();

      Assert.Throws<InvalidOperationException>(() => question.Resolve(21.5m, _time));
    }

    [Fact]
    public void Resolve_Cancelled_Throws()
    {
      var question = CreateQuestion();
      question.Cancel(_time);
      PassDeadline();

      Assert.Throws<InvalidOperationException>(() => question.Resolve(21.5m, _time));
    }

    [Fact]
    public void Resolve_AlreadyResolved_CorrectsAnswer()
    {
      var question = CreateQuestion();
      PassDeadline();
      question.Resolve(21.5m, _time);

      question.Resolve(30m, _time);

      Assert.Equal(30m, question.CorrectAnswer);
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
