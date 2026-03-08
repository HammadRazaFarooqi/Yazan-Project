using Data.Entities;
using Domain.Models;

namespace Data.Interfaces;

public interface ICourseRepository : IBaseRepository<CourseEntity, Course>
{
}
