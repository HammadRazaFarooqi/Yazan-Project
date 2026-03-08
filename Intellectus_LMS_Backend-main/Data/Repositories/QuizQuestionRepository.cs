using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public class QuizQuestionRepository(AppDbContext context) : IQuizQuestionRepository
{
    private readonly AppDbContext _context = context;

    public async Task<QuizQuestionEntity?> GetByIdWithOptionsAsync(string id)
    {
        return await _context.QuizQuestions
            .Include(q => q.Options.OrderBy(o => o.Order))
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<IEnumerable<QuizQuestionEntity>> GetByLessonIdWithOptionsAsync(string lessonId)
    {
        return await _context.QuizQuestions
            .Include(q => q.Options.OrderBy(o => o.Order))
            .Where(q => q.LessonId == lessonId)
            .OrderBy(q => q.Order)
            .ToListAsync();
    }

    public async Task<QuizQuestionEntity> AddAsync(QuizQuestionEntity entity)
    {
        await _context.QuizQuestions.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<QuizAttemptEntity> AddAttemptAsync(QuizAttemptEntity attempt)
    {
        await _context.QuizAttempts.AddAsync(attempt);
        await _context.SaveChangesAsync();
        return attempt;
    }

    public async Task AddAnswersAsync(IEnumerable<StudentQuizAnswerEntity> answers)
    {
        await _context.StudentQuizAnswers.AddRangeAsync(answers);
        await _context.SaveChangesAsync();
    }
}
