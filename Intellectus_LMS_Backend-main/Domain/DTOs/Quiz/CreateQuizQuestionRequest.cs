using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Quiz;

public class CreateQuizQuestionRequest
{
    [Required]
    [StringLength(36, MinimumLength = 36)]
    public string LessonId { get; set; } = null!;

    [Required]
    [StringLength(1000)]
    public string QuestionText { get; set; } = null!;

    [Required]
    [Range(0, 1)]
    public int QuestionType { get; set; }

    public int Order { get; set; }

    [Required]
    [MinLength(1)]
    public List<QuizOptionRequest> Options { get; set; } = new();
}

public class QuizOptionRequest
{
    [Required]
    [StringLength(500)]
    public string OptionText { get; set; } = null!;

    public bool IsCorrect { get; set; }

    public int Order { get; set; }
}
