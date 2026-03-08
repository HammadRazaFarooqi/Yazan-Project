using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

public class QuizAttemptEntity
{
    [Key]
    [Column(TypeName = "varchar(36)")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public virtual AppUser User { get; set; } = null!;

    [Required]
    [Column(TypeName = "varchar(36)")]
    public string LessonId { get; set; } = null!;

    [ForeignKey(nameof(LessonId))]
    public virtual LessonEntity Lesson { get; set; } = null!;

    [Required]
    [Column(TypeName = "datetime2")]
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public bool Passed { get; set; }

    public virtual ICollection<StudentQuizAnswerEntity> Answers { get; set; } = new List<StudentQuizAnswerEntity>();
}
