using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Domain.Models;

namespace Data.Repositories;


public class LessonRepository(AppDbContext context)
    : BaseRepository<LessonEntity, Lesson>(context), ILessonRepository
{
}
