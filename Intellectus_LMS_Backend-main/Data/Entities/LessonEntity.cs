using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Data.Entities;


public class LessonEntity
{
    [Key]
    [Column(TypeName = "varchar(36)")]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    [Required]
    [Column(TypeName = "varchar(36)")]
    public string CourseId { get; set; }

    [ForeignKey(nameof(CourseId))]
    public virtual CourseEntity Course { get; set; } = null!;

    [Required]
    [Column(TypeName = "nvarchar(200)")]
    public string LessonTitle { get; set; } = null!;

    [Required]
    [Column(TypeName = "nvarchar(300)")]
    public string Description { get; set; } = null!;

    [Required]
    [Column(TypeName = "date")]
    public DateTime StartDate { get; set; }

    [Required]
    [Column(TypeName = "date")]
    public DateTime EndDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "date")]
    public DateTime PublishedAt { get; set; }

    [Required]
    [Column(TypeName = "date")]
    public DateTime TimeLeft { get; set; }

    [Required]
    public int Status { get; set; }

    public bool IsDone { get; set; } 

}