using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.Forms.Edits;

public class EditUserFormData : UserFormData
{
    [Required(ErrorMessage = "User ID is required.")]
    [Display(Name = "User ID")]
    [StringLength(36)]
    public string Id { get; set; } = null!;
}