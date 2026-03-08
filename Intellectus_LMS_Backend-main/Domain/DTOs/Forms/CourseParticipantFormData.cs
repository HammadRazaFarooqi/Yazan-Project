namespace Domain.DTOs.Forms;

public class CourseParticipantFormData
{
    public string UserId { get; set; } = null!;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }

    public int CompletedLessonsCount { get; set; }
    public int TotalLessonsCount { get; set; }
}