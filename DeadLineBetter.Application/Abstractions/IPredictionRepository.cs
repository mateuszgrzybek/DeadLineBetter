using DeadLineBetter.Domain.Entities.Predictions;

namespace DeadLineBetter.Application.Abstractions
{
  public interface IPredictionRepository
  {
    Task<Prediction?> GetByQuestionAndUserAsync(Guid questionId, Guid userId, CancellationToken cancellationToken = default);
    void Add(Prediction prediction);
  }
}
