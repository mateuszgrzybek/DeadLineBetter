namespace DeadLineBetter.Domain.Entities.Questions
{
  public sealed class MultipleChoiceQuestion : Question
  {
    public IReadOnlyCollection<AnswerOption> AnswerOptions => _answerOptions.AsReadOnly();
    public Guid? CorrectAnswerOptionId { get; private set; }
    public override bool IsResolved => CorrectAnswerOptionId.HasValue;
    private const int MinAnswerOptionCount = 2;

    private const int MaxAnswerOptionCount = 4;
    private readonly List<AnswerOption> _answerOptions = [];

    private MultipleChoiceQuestion() { }

    private MultipleChoiceQuestion(Guid id, Guid groupId, Guid creatorUserId, string questionText, DateTimeOffset deadlineInUtc, TimeProvider timeProvider) : base(id, groupId, creatorUserId, questionText, deadlineInUtc, timeProvider) { }

    public static MultipleChoiceQuestion Create(Guid groupId, Guid creatorUserId, string questionText, DateTimeOffset deadlineInUtc, IEnumerable<string> answerOptions, TimeProvider timeProvider)
    {
      ArgumentNullException.ThrowIfNull(answerOptions);

      var options = answerOptions.ToList();

      EnsureInitialAnswerOptionCountAndUniqueness(options);

      var questionId = Guid.NewGuid();

      var multipleChoiceQuestion = new MultipleChoiceQuestion(questionId, groupId, creatorUserId, questionText, deadlineInUtc, timeProvider);

      foreach (var answerOption in options)
      {
        multipleChoiceQuestion._answerOptions.Add(new AnswerOption(Guid.NewGuid(), questionId, answerOption));
      }

      return multipleChoiceQuestion;
    }

    public void AddAnswerOption(string answerText, bool hasPredictions, TimeProvider timeProvider)
    {
      EnsureCanBeEdited(hasPredictions, timeProvider);

      if (_answerOptions.Count >= MaxAnswerOptionCount)
      {
        throw new InvalidOperationException($"A multiple-choice question cannot have more than {MaxAnswerOptionCount} answer options.");
      }

      ValidateAnswerOptionText(answerText);
      EnsureAnswerOptionIsUnique(answerText);

      _answerOptions.Add(new AnswerOption(Guid.NewGuid(), Id, answerText));
    }

    public void ChangeAnswerOption(Guid answerOptionId, string newAnswerText, bool hasPredictions, TimeProvider timeProvider)
    {
      EnsureCanBeEdited(hasPredictions, timeProvider);

      if (answerOptionId == Guid.Empty)
      {
        throw new ArgumentException("The ID of the answer option to edit cannot be empty", nameof(answerOptionId));
      }

      ValidateAnswerOptionText(newAnswerText);

      var matchingOption = _answerOptions.FirstOrDefault(answerOption => answerOption.Id == answerOptionId) ?? throw new InvalidOperationException("An answer option with the provided ID has not been found");

      EnsureAnswerOptionIsUnique(newAnswerText, answerOptionId);

      matchingOption.ChangeText(newAnswerText);
    }

    public void DeleteAnswerOption(Guid answerOptionId, bool hasPredictions, TimeProvider timeProvider)
    {
      EnsureCanBeEdited(hasPredictions, timeProvider);

      if (answerOptionId == Guid.Empty)
      {
        throw new ArgumentException("The ID of the answer option to delete cannot be empty", nameof(answerOptionId));
      }

      if (_answerOptions.Count <= MinAnswerOptionCount)
      {
        throw new InvalidOperationException($"Each multiple choice question must have at least {MinAnswerOptionCount} answer options.");
      }

      var matchingOption = _answerOptions.FirstOrDefault(answerOption => answerOption.Id == answerOptionId) ?? throw new InvalidOperationException("An answer option with the provided ID has not been found");

      _answerOptions.Remove(matchingOption);
    }

    public void Resolve(Guid correctAnswerOptionId, TimeProvider timeProvider)
    {
      EnsureCanBeResolved(timeProvider);

      if (correctAnswerOptionId == Guid.Empty)
      {
        throw new ArgumentException("The ID of the correct answer option cannot be empty", nameof(correctAnswerOptionId));
      }

      if (!_answerOptions.Any(answerOption => answerOption.Id == correctAnswerOptionId))
      {
        throw new InvalidOperationException("An answer option with the provided ID has not been found");
      }

      CorrectAnswerOptionId = correctAnswerOptionId;
    }

    private void EnsureAnswerOptionIsUnique(string answerOptionText, Guid? optionIdToExclude = null)
    {
      var trimmedText = answerOptionText.Trim();

      if (_answerOptions.Any(option => option.Id != optionIdToExclude && string.Equals(option.Text, trimmedText, StringComparison.OrdinalIgnoreCase)))
      {
        throw new ArgumentException("An answer option with this text already exists", nameof(answerOptionText));
      }
    }

    private static void EnsureInitialAnswerOptionCountAndUniqueness(IReadOnlyCollection<string> answerOptions)
    {
      if (answerOptions.Count < MinAnswerOptionCount)
      {
        throw new ArgumentException($"A multiple-choice question requires at least {MinAnswerOptionCount} answer options to be provided", nameof(answerOptions));
      }

      if (answerOptions.Count > MaxAnswerOptionCount)
      {
        throw new ArgumentException($"A multiple-choice question cannot have more than {MaxAnswerOptionCount} answer options", nameof(answerOptions));
      }

      foreach (var answerOption in answerOptions)
      {
        ValidateAnswerOptionText(answerOption);
      }

      var distinctAnswerOptionsCount = answerOptions.Select(answerOption => answerOption.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count();

      if (distinctAnswerOptionsCount != answerOptions.Count)
      {
        throw new ArgumentException("Each provided answer option must be unique", nameof(answerOptions));
      }
    }

    private static void ValidateAnswerOptionText(string answerOptionText)
    {
      AnswerOption.ValidateText(answerOptionText);
    }
  }
}
