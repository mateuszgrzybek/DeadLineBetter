using DeadLineBetter.Application.Abstractions;
using DeadLineBetter.Domain.Entities.Questions;
using DeadLineBetter.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeadLineBetter.Infrastructure.Repositories
{
  internal sealed class QuestionRepository(DeadLineBetterDbContext context) : IQuestionRepository
  {
    public async Task<Question?> GetByIdAsync(Guid questionId, CancellationToken cancellationToken = default)
    {
      return await context.Questions
        .Include(question => ((MultipleChoiceQuestion)question).AnswerOptions)
        .SingleOrDefaultAsync(question => question.Id == questionId, cancellationToken);
    }

    public async Task<bool> HasPredictionsAsync(Guid questionId, CancellationToken cancellationToken = default)
    {
      return await context.Predictions
        .AnyAsync(prediction => prediction.QuestionId == questionId, cancellationToken);
    }

    public void Add(Question question)
    {
      context.Questions.Add(question);
    }

    public void Remove(Question question)
    {
      context.Questions.Remove(question);
    }
  }
}
