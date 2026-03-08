using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

public class QuizQuestionEntity
{
    [Key]
    [Column(TypeName = "varchar(36)")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [Column(TypeName = "varchar(36)")]
    public string LessonId { get; set; } = null!;

    [ForeignKey(nameof(LessonId))]
    public virtual LessonEntity Lesson { get; set; } = null!;

    [Required]
    [Column(TypeName = "nvarchar(1000)")]
    public string QuestionText { get; set; } = null!;

    [Required]
    public int QuestionType { get; set; }

    public int Order { get; set; }

    public virtual ICollection<QuizOptionEntity> Options { get; set; } = new List<QuizOptionEntity>();
}
