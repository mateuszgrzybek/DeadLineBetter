namespace DeadLineBetter.Domain.Entities.Questions
{
  public sealed class MultipleChoiceQuestion : Question
  {
    public IReadOnlyCollection<AnswerOption> AnswerOptions => _answerOptions.AsReadOnly();
    public Guid? CorrectAnswerOptionId { get; private set; }
    private readonly List<AnswerOption> _answerOptions = [];

    private MultipleChoiceQuestion() { }

    private MultipleChoiceQuestion(Guid id, Guid groupId, Guid creatorUserId, string questionText, DateTimeOffset deadlineInUtc) : base(id, groupId, creatorUserId, questionText, deadlineInUtc) { }

    public static MultipleChoiceQuestion Create(Guid groupId, Guid creatorUserId, string questionText, DateTimeOffset deadlineInUtc, IEnumerable<string> answerOptions)
    {
      ArgumentNullException.ThrowIfNull(answerOptions);

      var options = answerOptions.ToList();

      EnsureInitialAnswerOptionCountAndUniqueness(options);

      var questionId = Guid.NewGuid();

      var mutlipleChoiceQuestion = new MultipleChoiceQuestion(questionId, groupId, creatorUserId, questionText, deadlineInUtc);

      foreach (var answerOption in answerOptions)
      {
        mutlipleChoiceQuestion._answerOptions.Add(new AnswerOption(Guid.NewGuid(), questionId, answerOption));
      }

      return mutlipleChoiceQuestion;
    }

    public void AddAnswerOption(string answerText, bool hasPredictions)
    {
      EnsureAnswerOptionsCanBeModified(hasPredictions);
      ValidateAnswerOptionText(answerText);
      EnsureNewAnswerOptionIsUnique(answerText);

      _answerOptions.Add(new AnswerOption(Guid.NewGuid(), Id, answerText));
    }

    public void ChangeAnswerOption(Guid answerOptionId, string newAnswerText, bool hasPredictions)
    {
      EnsureAnswerOptionsCanBeModified(hasPredictions);

      if (answerOptionId == Guid.Empty)
      {
        throw new ArgumentException("The ID of the answer option to edit cannot be empty", nameof(answerOptionId));
      }

      ValidateAnswerOptionText(newAnswerText);

      var matchingOption = _answerOptions.FirstOrDefault(answerOption => answerOption.Id == answerOptionId) ?? throw new InvalidOperationException("An answer option with the provided ID has not been found");

      if (_answerOptions.Any(option => option.Id != answerOptionId && string.Equals(option.Text, newAnswerText.Trim(), StringComparison.OrdinalIgnoreCase)))
      {
        throw new ArgumentException("An answer option with this text already exists", nameof(newAnswerText));
      }

      matchingOption.ChangeText(newAnswerText);
    }

    public void DeleteAnswerOption(Guid answerOptionId, bool hasPredictions)
    {
      EnsureAnswerOptionsCanBeModified(hasPredictions);

      if (answerOptionId == Guid.Empty)
      {
        throw new ArgumentException("The ID of the answer option to delete cannot be empty", nameof(answerOptionId));
      }

      if (_answerOptions.Count <= 2)
      {
        throw new InvalidOperationException("Each multiple choice question must have at least 2 answer options.");
      }

      var matchingOption = _answerOptions.FirstOrDefault(answerOption => answerOption.Id == answerOptionId) ?? throw new InvalidOperationException("An answer option with the provided ID has not been found");

      _answerOptions.Remove(matchingOption);
    }
    public void Resolve(Guid correctAnswerOptionId)
    {
      EnsureCanBeResolved();

      var matchingOption = _answerOptions.FirstOrDefault(answerOption => answerOption.Id == correctAnswerOptionId) ?? throw new InvalidOperationException("An answer option with the provided ID has not been found");

      CorrectAnswerOptionId = correctAnswerOptionId;
    }

    private void EnsureAnswerOptionsCanBeModified(bool hasPredictions)
    {
      if (hasPredictions) throw new InvalidOperationException("Answer options cannot be modified if predictions were already submitted");

      if (DateTimeOffset.UtcNow >= DeadlineInUtc) throw new InvalidOperationException("Answer options cannot be modified after the prediction submission deadline has passed");
    }
    private void EnsureNewAnswerOptionIsUnique(string answerOption)
    {
      if (_answerOptions.Any(option => string.Equals(option.Text, answerOption.Trim(), StringComparison.OrdinalIgnoreCase)))
      {
        throw new ArgumentException("An answer option with this text already exists", nameof(answerOption));
      }
    }

    private static void EnsureInitialAnswerOptionCountAndUniqueness(IReadOnlyCollection<string> answerOptions)
    {
      if (answerOptions.Count < 2) //TODO: Move to consts
      {
        throw new ArgumentException("A multiple-choice question requires at least 2 answer options to be provided", nameof(answerOptions));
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
      if (string.IsNullOrWhiteSpace(answerOptionText))
      {
        throw new ArgumentException("Answer option cannot be empty or white-space only", nameof(answerOptionText));
      }
    }
  }
}
