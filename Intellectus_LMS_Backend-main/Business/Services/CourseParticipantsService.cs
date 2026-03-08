using Business.Interfaces;
using Business.Models;
using Data.Interfaces;

namespace Business.Services;

public class CourseParticipantsService(ICourseParticipantRepository query)
    : ICourseParticipantsService
{
    private readonly ICourseParticipantRepository _query = query;

    private static bool IsValidId(string? id)
        => !string.IsNullOrWhiteSpace(id) && id.Length == 36;   

    public async Task<CourseParticipantsCountServiceResult> GetActiveCountAsync(string courseId)
    {
        if (!IsValidId(courseId))
            return new CourseParticipantsCountServiceResult
            {
                Succeeded = false,
                StatusCode = 400,
                Error = "Invalid course ID format."
            };
        var dto = await _query.GetActiveCountAsync(courseId);

        return new CourseParticipantsCountServiceResult
        {
            Succeeded = true,
            StatusCode = 200,
            Count = dto.ActiveParticipants
        };
    }
    public async Task<CourseParticipantsProgressServiceResult> GetParticipantsAsync(string courseId, string? sort = null)
    {
        if (!IsValidId(courseId))
            return new CourseParticipantsProgressServiceResult
            {
                Succeeded = false,
                StatusCode = 400,
                Error = "Invalid course ID format."
            };
        var items = await _query.GetParticipantsAsync(courseId, sort);
        return new CourseParticipantsProgressServiceResult
        {
            Succeeded = true,
            StatusCode = 200,
            Result = items
        };
    }
}
