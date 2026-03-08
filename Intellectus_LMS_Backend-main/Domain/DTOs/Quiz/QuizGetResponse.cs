namespace Domain.DTOs.Quiz;

public class QuizGetResponse
{
    public List<QuizQuestionDto> Questions { get; set; } = new();
}

public class QuizQuestionDto
{
    public string Id { get; set; } = null!;
    public string QuestionText { get; set; } = null!;
    public int QuestionType { get; set; }
    public int Order { get; set; }
    public List<QuizOptionDto> Options { get; set; } = new();
}

public class QuizOptionDto
{
    public string Id { get; set; } = null!;
    public string OptionText { get; set; } = null!;
    public int Order { get; set; }
}
