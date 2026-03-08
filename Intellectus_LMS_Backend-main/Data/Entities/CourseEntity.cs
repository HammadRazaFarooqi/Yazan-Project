using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities;

public class CourseEntity
{
    [Key]
    [Column(TypeName = "varchar(36)")]
    public string? Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [Column(TypeName = "nvarchar(200)")]
    public string Name { get; set; } = null!;

    [Required]
    [Column(TypeName = "date")]
    public DateTime StartDate { get; set; }

    [Required]
    [Column(TypeName = "date")]
    public DateTime EndDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public virtual ICollection<CourseEnrollmentEntity> Enrollments { get; set; } = new List<CourseEnrollmentEntity>();

}
