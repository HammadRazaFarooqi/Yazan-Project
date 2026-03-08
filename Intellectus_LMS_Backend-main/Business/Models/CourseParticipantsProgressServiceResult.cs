using Domain.DTOs.Forms;

namespace Business.Models;

public class CourseParticipantsProgressServiceResult : ServiceResult
{
    public IEnumerable<CourseParticipantFormData>? Result { get; set; }
}
