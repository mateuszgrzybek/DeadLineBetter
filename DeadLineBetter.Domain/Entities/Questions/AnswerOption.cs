namespace DeadLineBetter.Domain.Entities.Questions
{
  public sealed class AnswerOption
  {
    public const int MaxTextLength = 128;

    public Guid Id { get; private set; }
    public Guid QuestionId { get; private set; }
    public string Text { get; private set; } = string.Empty;

    private AnswerOption() { }

    internal AnswerOption(Guid id, Guid questionId, string text)
    {
      if (id == Guid.Empty)
      {
        throw new ArgumentException("Answer option ID cannot be empty.", nameof(id));
      }

      if (questionId == Guid.Empty)
      {
        throw new ArgumentException("Question ID cannot be empty.", nameof(questionId));
      }

      Id = id;
      QuestionId = questionId;
      Text = ValidateText(text);
    }

    internal void ChangeText(string newText)
    {
      Text = ValidateText(newText);
    }

    internal static string ValidateText(string text)
    {
      if (string.IsNullOrWhiteSpace(text))
      {
        throw new ArgumentException("Answer option text cannot be empty or white-space only.", nameof(text));
      }

      var trimmedText = text.Trim();

      if (trimmedText.Length > MaxTextLength)
      {
        throw new ArgumentException($"Answer option text cannot be longer than {MaxTextLength} characters.", nameof(text));
      }

      return trimmedText;
    }
  }
}
