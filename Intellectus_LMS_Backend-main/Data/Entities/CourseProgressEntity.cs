using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index(nameof(CourseId), nameof(UserId), IsUnique = true)]
public class CourseProgressEntity
{
    [Key]
    [Column(TypeName = "varchar(36)")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [Column(TypeName = "varchar(36)")]
    public string CourseId { get; set; } = null!;

    [Required]
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;

    [Column(TypeName = "nvarchar(20)")]
    public string Status { get; private set; } = "Enrolled";

    public DateTime? CompletedAt { get; private set; }

    public virtual CourseEntity Course { get; set; } = null!;
    public virtual AppUser User { get; set; } = null!;

    public void Assign() => Status = "Ongoing";

    public void Approve()
    {
        Status = "Completed";
        CompletedAt = DateTime.UtcNow;
    }
}