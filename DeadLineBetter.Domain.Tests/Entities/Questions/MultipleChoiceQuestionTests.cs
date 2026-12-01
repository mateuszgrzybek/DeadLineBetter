using DeadLineBetter.Domain.Entities.Questions;
using Microsoft.Extensions.Time.Testing;

namespace DeadLineBetter.Domain.Tests.Entities.Questions
{
  public class MultipleChoiceQuestionTests
  {
    private readonly FakeTimeProvider _time = new(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero));

    [Fact]
    public void Create_ValidOptions_OptionsCreatedWithTrimmedTextAndStableIds()
    {
      var question = CreateQuestion("  Yes ", "No");

      Assert.Equal(["Yes", "No"], question.AnswerOptions.Select(option => option.Text));
      Assert.All(question.AnswerOptions, option =>
      {
        Assert.NotEqual(Guid.Empty, option.Id);
        Assert.Equal(question.Id, option.QuestionId);
      });
      Assert.Null(question.CorrectAnswerOptionId);
    }

    [Fact]
    public void Create_FewerThanTwoOptions_Throws()
    {
      Assert.Throws<ArgumentException>(() => CreateQuestion("Yes"));
    }

    [Fact]
    public void Create_MoreThanFourOptions_Throws()
    {
      Assert.Throws<ArgumentException>(() => CreateQuestion("A", "B", "C", "D", "E"));
    }

    [Fact]
    public void Create_DuplicateOptionsIgnoringCaseAndWhitespace_Throws()
    {
      Assert.Throws<ArgumentException>(() => CreateQuestion("Yes", " yes "));
    }

    [Fact]
    public void Create_OptionTextTooLong_Throws()
    {
      Assert.Throws<ArgumentException>(() => CreateQuestion("Yes", new string('a', AnswerOption.MaxTextLength + 1)));
    }

    [Fact]
    public void AddAnswerOption_Valid_OptionAdded()
    {
      var question = CreateQuestion("Yes", "No");

      question.AddAnswerOption("Maybe", hasPredictions: false, _time);

      Assert.Contains(question.AnswerOptions, option => option.Text == "Maybe");
    }

    [Fact]
    public void AddAnswerOption_AlreadyFourOptions_Throws()
    {
      var question = CreateQuestion("A", "B", "C", "D");

      Assert.Throws<InvalidOperationException>(() => question.AddAnswerOption("E", hasPredictions: false, _time));
    }

    [Fact]
    public void AddAnswerOption_Duplicate_Throws()
    {
      var question = CreateQuestion("Yes", "No");

      Assert.Throws<ArgumentException>(() => question.AddAnswerOption("NO", hasPredictions: false, _time));
    }

    [Fact]
    public void AddAnswerOption_WithPredictions_Throws()
    {
      var question = CreateQuestion("Yes", "No");

      Assert.Throws<InvalidOperationException>(() => question.AddAnswerOption("Maybe", hasPredictions: true, _time));
    }

    [Fact]
    public void ChangeAnswerOption_Valid_TextChangedAndIdKept()
    {
      var question = CreateQuestion("Yes", "No");
      var option = question.AnswerOptions.First();

      question.ChangeAnswerOption(option.Id, "Definitely", hasPredictions: false, _time);

      Assert.Equal("Definitely", question.AnswerOptions.Single(o => o.Id == option.Id).Text);
    }

    [Fact]
    public void ChangeAnswerOption_SameTextDifferentCase_Allowed()
    {
      var question = CreateQuestion("Yes", "No");
      var option = question.AnswerOptions.First();

      question.ChangeAnswerOption(option.Id, "YES", hasPredictions: false, _time);

      Assert.Equal("YES", option.Text);
    }

    [Fact]
    public void ChangeAnswerOption_DuplicateOfOtherOption_Throws()
    {
      var question = CreateQuestion("Yes", "No");
      var option = question.AnswerOptions.First();

      Assert.Throws<ArgumentException>(() => question.ChangeAnswerOption(option.Id, "no", hasPredictions: false, _time));
    }

    [Fact]
    public void DeleteAnswerOption_AboveMinimum_OptionRemoved()
    {
      var question = CreateQuestion("Yes", "No", "Maybe");
      var option = question.AnswerOptions.Last();

      question.DeleteAnswerOption(option.Id, hasPredictions: false, _time);

      Assert.Equal(2, question.AnswerOptions.Count);
      Assert.DoesNotContain(question.AnswerOptions, o => o.Id == option.Id);
    }

    [Fact]
    public void DeleteAnswerOption_AtMinimum_Throws()
    {
      var question = CreateQuestion("Yes", "No");

      Assert.Throws<InvalidOperationException>(() => question.DeleteAnswerOption(question.AnswerOptions.First().Id, hasPredictions: false, _time));
    }

    [Fact]
    public void DeleteAnswerOption_AfterDeadline_Throws()
    {
      var question = CreateQuestion("Yes", "No", "Maybe");
      PassDeadline();

      Assert.Throws<InvalidOperationException>(() => question.DeleteAnswerOption(question.AnswerOptions.First().Id, hasPredictions: false, _time));
    }

    [Fact]
    public void Resolve_OptionOfThisQuestion_Resolved()
    {
      var question = CreateQuestion("Yes", "No");
      var option = question.AnswerOptions.First();
      PassDeadline();

      question.Resolve(option.Id, _time);

      Assert.Equal(option.Id, question.CorrectAnswerOptionId);
      Assert.True(question.IsResolved);
    }

    [Fact]
    public void Resolve_UnknownOption_Throws()
    {
      var question = CreateQuestion("Yes", "No");
      PassDeadline();

      Assert.Throws<InvalidOperationException>(() => question.Resolve(Guid.NewGuid(), _time));
    }

    [Fact]
    public void Resolve_BeforeDeadline_Throws()
    {
      var question = CreateQuestion("Yes", "No");

      Assert.Throws<InvalidOperationException>(() => question.Resolve(question.AnswerOptions.First().Id, _time));
    }

    private MultipleChoiceQuestion CreateQuestion(params string[] options)
    {
      return MultipleChoiceQuestion.Create(Guid.NewGuid(), Guid.NewGuid(), "Will it rain?", _time.GetUtcNow().AddDays(1), options, _time);
    }

    private void PassDeadline()
    {
      _time.Advance(TimeSpan.FromDays(2));
    }
  }
}
