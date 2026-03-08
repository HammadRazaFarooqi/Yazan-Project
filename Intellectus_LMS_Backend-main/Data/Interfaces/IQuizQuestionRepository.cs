using Data.Entities;

namespace Data.Interfaces;

public interface IQuizQuestionRepository
{
    Task<QuizQuestionEntity?> GetByIdWithOptionsAsync(string id);
    Task<IEnumerable<QuizQuestionEntity>> GetByLessonIdWithOptionsAsync(string lessonId);
    Task<QuizQuestionEntity> AddAsync(QuizQuestionEntity entity);
    Task<QuizAttemptEntity> AddAttemptAsync(QuizAttemptEntity attempt);
    Task AddAnswersAsync(IEnumerable<StudentQuizAnswerEntity> answers);
}
