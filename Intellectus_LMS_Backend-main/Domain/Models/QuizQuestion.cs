using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class QuizQuestion
{
    public string? Id { get; set; }
    
    [Required]
    public string LessonId { get; set; } = null!;

    [Required]
    [StringLength(1000)]
    public string QuestionText { get; set; } = null!;

    /// <summary>0 = SingleChoice, 1 = MultipleChoice</summary>
    [Required]
    public int QuestionType { get; set; }

    public int Order { get; set; }

    public ICollection<QuizOption>? Options { get; set; }
}
