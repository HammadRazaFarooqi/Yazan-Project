using Data.Entities;
using Domain.Models;

namespace Data.Interfaces;

public interface ICourseProgressRepository
       : IBaseRepository<CourseProgressEntity, CourseProgress>
{
}
