namespace Domain.Models;

public class QuizAttempt
{
    public string? Id { get; set; }
    public string UserId { get; set; } = null!;
    public string LessonId { get; set; } = null!;
    public DateTime SubmittedAt { get; set; }
    public bool Passed { get; set; }
}
