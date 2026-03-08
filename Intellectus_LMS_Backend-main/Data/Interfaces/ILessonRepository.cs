using Data.Entities;
using Domain.Models;

namespace Data.Interfaces;

public interface ILessonRepository : IBaseRepository<LessonEntity, Lesson>

{
}