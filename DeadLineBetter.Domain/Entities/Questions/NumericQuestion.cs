namespace DeadLineBetter.Domain.Entities.Questions
{
  public sealed class NumericQuestion : Question
  {
    public decimal? CorrectAnswer { get; private set; }
    public override bool IsResolved => CorrectAnswer.HasValue;

    private NumericQuestion() { }

    private NumericQuestion(Guid id, Guid groupId, Guid creatorUserId, string questionText, DateTimeOffset deadlineInUtc, TimeProvider timeProvider) : base(id, groupId, creatorUserId, questionText, deadlineInUtc, timeProvider) { }

    public static NumericQuestion Create(Guid groupId, Guid creatorUserId, string questionText, DateTimeOffset deadlineInUtc, TimeProvider timeProvider)
    {
      return new NumericQuestion(Guid.NewGuid(), groupId, creatorUserId, questionText, deadlineInUtc, timeProvider);
    }

    public void Resolve(decimal correctAnswer, TimeProvider timeProvider)
    {
      EnsureCanBeResolved(timeProvider);

      CorrectAnswer = correctAnswer;
    }
  }
}
