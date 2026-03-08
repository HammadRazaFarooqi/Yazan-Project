using Data.Entities;

namespace Data.Interfaces;

public interface ILessonProgressRepository
{
    Task<LessonProgressEntity?> FindByUserAndLessonAsync(string userId, string lessonId);
    Task<LessonProgressEntity> AddAsync(LessonProgressEntity entity);
    Task<bool> UpdateAsync(LessonProgressEntity entity);
}
