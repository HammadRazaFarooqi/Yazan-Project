using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

public class LessonProgressEntity
{
    [Key]
    [Column(TypeName = "varchar(36)")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;
    public virtual AppUser User { get; set; } = null!;

    [Required]
    [Column(TypeName = "varchar(36)")]
    public string LessonId { get; set; } = null!;
    public virtual LessonEntity Lesson { get; set; } = null!;

    [Column(TypeName = "nvarchar(20)")]
    public string Status { get; private set; } = "Ongoing";

    [Column(TypeName = "date")]
    public DateTime? CompletedAt { get; private set; }

    public void MarkCompleted()
    {
        Status = "Completed";
        CompletedAt ??= DateTime.UtcNow;
    }
}
