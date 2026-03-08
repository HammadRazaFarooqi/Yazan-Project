namespace Domain.Models;

public class CourseProgress
{
    public string Id { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public string CourseId { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTime? CompletedAt { get; set; }
}
