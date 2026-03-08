using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Domain.DTOs.Forms.Edits;

public class EditLessonFormData : LessonFormData
{
    [Required(ErrorMessage = "Required")]
    [StringLength(36)]
    public string Id { get; set; } = null!;
}
