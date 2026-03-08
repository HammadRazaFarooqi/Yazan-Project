using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Forms;

public class CourseFormData
{
    [Required(ErrorMessage = "Required")]
    [StringLength(200)]
    [Display(Name = "Course name", Prompt = "Enter course name")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Required")]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "Required")]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }
}
