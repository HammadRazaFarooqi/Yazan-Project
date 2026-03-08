using Data.Entities;
using Domain.Models;

namespace Data.Interfaces;

public interface ICourseEnrollmentRepository
    : IBaseRepository<CourseEnrollmentEntity, CourseEnrollment>
{
}