using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

public class CourseEnrollmentEntity
{
    [Key]
    [Column(TypeName = "varchar(36)")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [ForeignKey(nameof(User))]
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;
    public virtual AppUser User { get; set; } = null!;

    [Required]
    [ForeignKey(nameof(Course))]
    [Column(TypeName = "varchar(36)")]
    public string CourseId { get; set; } = null!;
    public virtual CourseEntity Course { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;
    public DateTime? UnenrolledAt { get; set; }

    // Optional: track progress or completion
    // public double Progress { get; set; } = 0.0;
}