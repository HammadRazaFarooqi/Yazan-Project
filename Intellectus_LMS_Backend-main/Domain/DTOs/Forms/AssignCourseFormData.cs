using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Forms;

public class AssignCourseFormData
{
    [StringLength(36)]
    public string UserId { get; set; } = null!;
}
