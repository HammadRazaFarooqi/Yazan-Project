using Data.Contexts;
using Data.Interfaces;
using Domain.DTOs.Forms;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public class CourseParticipantRepository(AppDbContext context) : ICourseParticipantRepository
{
    private readonly AppDbContext _context = context;

    public async Task<CourseParticipantCountFormData> GetActiveCountAsync(string courseId)
    {
        var count = await _context.CourseEnrollments
            .CountAsync(e => e.CourseId == courseId && e.IsActive);

        return new CourseParticipantCountFormData
        {
            CourseId = courseId,
            ActiveParticipants = count
        };
    }

    public async Task<IEnumerable<CourseParticipantFormData>> GetParticipantsAsync(string courseId, string? sort)
    {
        var totalLessons = await _context.Lessons
            .CountAsync(l => l.CourseId == courseId);

        var query =
            from e in _context.CourseEnrollments
            join u in _context.Users on e.UserId equals u.Id
            where e.CourseId == courseId && e.IsActive
            join lp in _context.LessonProgress on u.Id equals lp.UserId into lps
            select new CourseParticipantFormData
            {
                UserId = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                CompletedLessonsCount = lps.Count(x =>
                    x.Status == "Completed" &&
                    x.Lesson.CourseId == courseId),
                TotalLessonsCount = totalLessons
            };

        query = sort?.ToLower() switch
        {
            "progress_desc" => query.OrderByDescending(x => x.CompletedLessonsCount),
            "progress_asc" => query.OrderBy(x => x.CompletedLessonsCount),
            _ => query.OrderBy(x => x.LastName).ThenBy(x => x.FirstName)
        };

        return await query.ToListAsync();
    }
}