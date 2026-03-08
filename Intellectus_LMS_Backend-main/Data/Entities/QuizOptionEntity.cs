using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

public class QuizOptionEntity
{
    [Key]
    [Column(TypeName = "varchar(36)")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [Column(TypeName = "varchar(36)")]
    public string QuizQuestionId { get; set; } = null!;

    [ForeignKey(nameof(QuizQuestionId))]
    public virtual QuizQuestionEntity QuizQuestion { get; set; } = null!;

    [Required]
    [Column(TypeName = "nvarchar(500)")]
    public string OptionText { get; set; } = null!;

    public bool IsCorrect { get; set; }

    public int Order { get; set; }
}
