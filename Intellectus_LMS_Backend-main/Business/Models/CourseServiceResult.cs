using Domain.Models;

namespace Business.Models;

public interface ICourseServiceResult
{
    IEnumerable<Course>? Result { get; set; }
}

public class CourseServiceResult : ServiceResult, ICourseServiceResult
{
    public IEnumerable<Course>? Result { get; set; }
}
