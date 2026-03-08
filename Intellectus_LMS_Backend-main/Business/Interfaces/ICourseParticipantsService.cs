using Business.Models;

namespace Business.Interfaces;

public interface ICourseParticipantsService
{
    Task<CourseParticipantsCountServiceResult> GetActiveCountAsync(string courseId);
    Task<CourseParticipantsProgressServiceResult> GetParticipantsAsync(string courseId, string? sort = null);
}
