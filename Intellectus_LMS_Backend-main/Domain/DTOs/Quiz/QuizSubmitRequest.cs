using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Quiz;

public class QuizSubmitRequest
{
    [Required]
    [StringLength(36, MinimumLength = 36)]
    public string LessonId { get; set; } = null!;

    [Required]
    [MinLength(1)]
    public List<QuizAnswerRequest> Answers { get; set; } = new();
}

public class QuizAnswerRequest
{
    [Required]
    [StringLength(36, MinimumLength = 36)]
    public string QuestionId { get; set; } = null!;

    [Required]
    [MinLength(1)]
    public List<string> SelectedOptionIds { get; set; } = new();
}
