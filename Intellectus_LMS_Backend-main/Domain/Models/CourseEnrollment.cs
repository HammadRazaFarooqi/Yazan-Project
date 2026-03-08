namespace Domain.Models;

public class CourseEnrollment
{
    public string Id { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public string CourseId { get; set; } = null!;
    public bool IsActive { get; set; }
    public DateTime EnrolledAt { get; set; }
    public DateTime? UnenrolledAt { get; set; }
}