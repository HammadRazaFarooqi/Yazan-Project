using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

public class StudentQuizAnswerEntity
{
    [Key]
    [Column(TypeName = "varchar(36)")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [Column(TypeName = "varchar(36)")]
    public string QuizAttemptId { get; set; } = null!;

    [ForeignKey(nameof(QuizAttemptId))]
    public virtual QuizAttemptEntity QuizAttempt { get; set; } = null!;

    [Required]
    [Column(TypeName = "varchar(36)")]
    public string QuizQuestionId { get; set; } = null!;

    [ForeignKey(nameof(QuizQuestionId))]
    public virtual QuizQuestionEntity QuizQuestion { get; set; } = null!;

    [Required]
    [Column(TypeName = "varchar(36)")]
    public string QuizOptionId { get; set; } = null!;

    [ForeignKey(nameof(QuizOptionId))]
    public virtual QuizOptionEntity QuizOption { get; set; } = null!;
}
