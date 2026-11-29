using DeadLineBetter.Domain.Enums;

namespace DeadLineBetter.Domain.Entities.Questions
{
  public abstract class Question
  {
    public const int MaxQuestionTextLength = 256;

    public Guid Id { get; private set; }
    public Guid GroupId { get; private set; }
    public Guid CreatorUserId { get; private set; }
    public string QuestionText { get; private set; } = string.Empty;
    public DateTimeOffset DeadlineInUtc { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? CancelledAtUtc { get; private set; }

    public bool IsCancelled => CancelledAtUtc.HasValue;
    public abstract bool IsResolved { get; }

    public QuestionState State
    {
      get
      {
        if (IsCancelled) return QuestionState.Cancelled;
        if (IsResolved) return QuestionState.Resolved;
        return DateTimeOffset.UtcNow >= DeadlineInUtc ? QuestionState.Locked : QuestionState.Open;
      }
    }

    protected Question() { }

    internal Question(Guid id, Guid groupId, Guid creatorUserId, string questionText, DateTimeOffset deadlineInUtc)
    {
      if (id == Guid.Empty)
      {
        throw new ArgumentException("Question ID cannot be empty", nameof(id));
      }

      if (groupId == Guid.Empty)
      {
        throw new ArgumentException("Group ID cannot be empty.", nameof(groupId));
      }

      if (creatorUserId == Guid.Empty)
      {
        throw new ArgumentException("Creator user ID cannot be empty.", nameof(creatorUserId));
      }

      var utcNow = DateTimeOffset.UtcNow;

      Id = id;
      GroupId = groupId;
      CreatorUserId = creatorUserId;
      QuestionText = ValidateQuestionText(questionText);
      DeadlineInUtc = ValidateDeadline(deadlineInUtc, utcNow);
      CreatedAtUtc = utcNow;
    }

    public void ChangeQuestionText(string newQuestionText, bool hasPredictions)
    {
      EnsureCanBeEdited(hasPredictions);

      QuestionText = ValidateQuestionText(newQuestionText);
    }

    public void ChangeDeadline(DateTimeOffset newDeadlineInUtc, bool hasPredictions)
    {
      EnsureCanBeEdited(hasPredictions);

      DeadlineInUtc = ValidateDeadline(newDeadlineInUtc, DateTimeOffset.UtcNow);
    }

    public void Cancel()
    {
      if (IsCancelled)
      {
        throw new InvalidOperationException("The question has already been cancelled.");
      }

      if (IsResolved)
      {
        throw new InvalidOperationException("Resolved questions cannot be cancelled.");
      }

      CancelledAtUtc = DateTimeOffset.UtcNow;
    }

    public void EnsureCanBeEdited(bool hasPredictions)
    {
      if (IsCancelled)
      {
        throw new InvalidOperationException("Cancelled questions cannot be edited.");
      }

      if (hasPredictions)
      {
        throw new InvalidOperationException("Questions with predictions cannot be edited.");
      }

      if (DateTimeOffset.UtcNow >= DeadlineInUtc)
      {
        throw new InvalidOperationException("Questions cannot be edited after their deadline.");
      }
    }
    public void EnsureCanBeDeleted(bool hasPredictions)
    {
      if (hasPredictions) throw new InvalidOperationException("Questions with predictions cannot be deleted.");

      if (DateTimeOffset.UtcNow >= DeadlineInUtc) throw new InvalidOperationException("Questions cannot be deleted after their deadline.");
    }

    protected void EnsureCanBeResolved()
    {
      if (IsCancelled)
      {
        throw new InvalidOperationException("Cancelled questions cannot be resolved.");
      }

      if (DateTimeOffset.UtcNow < DeadlineInUtc)
      {
        throw new InvalidOperationException("Questions can only be resolved after their deadline.");
      }
    }

    private static string ValidateQuestionText(string questionText)
    {
      if (string.IsNullOrWhiteSpace(questionText))
      {
        throw new ArgumentException("Question text cannot be empty or whitespace.", nameof(questionText));
      }

      var trimmedQuestionText = questionText.Trim();

      if (trimmedQuestionText.Length > MaxQuestionTextLength)
      {
        throw new ArgumentException($"Question text cannot be longer than {MaxQuestionTextLength} characters.", nameof(questionText));
      }

      return trimmedQuestionText;
    }

    private static DateTimeOffset ValidateDeadline(DateTimeOffset deadlineInUtc, DateTimeOffset utcNow)
    {
      if (deadlineInUtc <= utcNow)
      {
        throw new ArgumentException("Question deadline must be in the future from now", nameof(deadlineInUtc));
      }

      return deadlineInUtc;
    }
  }
}
