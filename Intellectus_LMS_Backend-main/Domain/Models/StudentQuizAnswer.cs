using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class StudentQuizAnswer
{
    public string? Id { get; set; }
    
    [Required]
    public string QuizAttemptId { get; set; } = null!;

    [Required]
    public string QuizQuestionId { get; set; } = null!;

    [Required]
    public string QuizOptionId { get; set; } = null!;
}
