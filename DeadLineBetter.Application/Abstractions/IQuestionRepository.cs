using DeadLineBetter.Domain.Entities.Questions;

namespace DeadLineBetter.Application.Abstractions
{
  public interface IQuestionRepository
  {
    Task<Question?> GetByIdAsync(Guid questionId, CancellationToken cancellationToken = default);
    Task<bool> HasPredictionsAsync(Guid questionId, CancellationToken cancellationToken = default);
    void Add(Question question);
    void Remove(Question question);
  }
}
