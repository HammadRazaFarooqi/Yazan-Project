using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.Models;

public class Lesson
{
    public string? Id { get; set; }
    
    [Required]
    public string CourseId { get; set; }

    public string LessonTitle { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime PublishedAt { get; set; }
    public DateTime TimeLeft { get; set; } 
    public int Status { get; set; }
    public bool IsDone { get; set; }
}
