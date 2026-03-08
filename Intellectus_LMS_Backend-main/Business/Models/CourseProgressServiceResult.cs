using Domain.Models;

namespace Business.Models;

public class CourseProgressServiceResult : ServiceResult
{
    public IEnumerable<CourseProgress>? Result { get; set; }

    public static CourseProgressServiceResult Fail(int statusCode, string error) =>
        new() { Succeeded = false, StatusCode = statusCode, Error = error };
}
