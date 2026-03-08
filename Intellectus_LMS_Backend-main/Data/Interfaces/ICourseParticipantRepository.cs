using Domain.DTOs.Forms;

namespace Data.Interfaces;

public interface ICourseParticipantRepository
{
    Task<CourseParticipantCountFormData> GetActiveCountAsync(string courseId);
    Task<IEnumerable<CourseParticipantFormData>> GetParticipantsAsync(string courseId, string? sort);
}