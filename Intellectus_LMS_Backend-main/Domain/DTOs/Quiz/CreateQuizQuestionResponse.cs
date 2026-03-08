namespace Domain.DTOs.Quiz;

public class CreateQuizQuestionResponse
{
    public string Id { get; set; } = null!;
    public string LessonId { get; set; } = null!;
    public string QuestionText { get; set; } = null!;
    public int QuestionType { get; set; }
    public int Order { get; set; }
    public List<QuizOptionResponse> Options { get; set; } = new();
}

public class QuizOptionResponse
{
    public string Id { get; set; } = null!;
    public string OptionText { get; set; } = null!;
    public bool IsCorrect { get; set; }
    public int Order { get; set; }
}
