using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class QuizOption
{
    public string? Id { get; set; }
    
    [Required]
    public string QuizQuestionId { get; set; } = null!;

    [Required]
    [StringLength(500)]
    public string OptionText { get; set; } = null!;

    public bool IsCorrect { get; set; }

    public int Order { get; set; }
}
