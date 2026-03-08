using Domain.Models;

namespace Business.Models;

public class CourseEnrollmentServiceResult : ServiceResult
{
    public CourseEnrollment? Result { get; set; }

    public static CourseEnrollmentServiceResult Fail(int statusCode, string error) =>
        new() { Succeeded = false, StatusCode = statusCode, Error = error };
}