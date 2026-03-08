namespace Domain.DTOs.Quiz;

public class QuizSubmitResponse
{
    public bool Passed { get; set; }
    public string Message { get; set; } = null!;
    public string? LessonStatus { get; set; }
}
