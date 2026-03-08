using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Domain.Models;

namespace Data.Repositories;

public class CourseProgressRepository(AppDbContext context)
    : BaseRepository<CourseProgressEntity, CourseProgress>(context),
      ICourseProgressRepository
{
}
