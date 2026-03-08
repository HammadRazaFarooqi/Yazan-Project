using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.DTOs.Forms.Edits;

public class EditCourseFormData : CourseFormData
{
    [Required(ErrorMessage = "Required")]
    [StringLength(36)]
    public string Id { get; set; } = null!;
}