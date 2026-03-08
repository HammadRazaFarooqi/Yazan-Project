namespace Domain.DTOs.Forms;

public class CourseParticipantCountFormData
{
    public string CourseId { get; set; } = null!;
    public int ActiveParticipants { get; set; }
}