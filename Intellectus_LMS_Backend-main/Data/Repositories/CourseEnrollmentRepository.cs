using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Domain.Models;

namespace Data.Repositories;

public class CourseEnrollmentRepository(AppDbContext context)
    : BaseRepository<CourseEnrollmentEntity, CourseEnrollment>(context), ICourseEnrollmentRepository
{
}