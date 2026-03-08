using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.DTOs.Forms;

public class LessonFormData
{
    [Required]
    public string CourseId { get; set; } = null!;

    [Required(ErrorMessage = "Required")]
    [StringLength(200)]
    [Display(Name = "Lesson title", Prompt = "Enter lesson title")]
    public string LessonTitle { get; set; } = null!;

    [Required(ErrorMessage = "Required")]
    [StringLength(300)]
    [Display(Name = "Lesson description", Prompt = "Enter lesson description")]
    public string Description { get; set; } = null!;


    [Required(ErrorMessage = "Required")]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "Required")]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    [Required(ErrorMessage = "Required")]
    [DataType(DataType.Date)]
    public DateTime TimeLeft { get; set; }


    [Required]
    public int Status { get; set; }
    public bool IsDone { get; set; }
}
