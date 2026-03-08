using Domain.Models;

namespace Business.Models;

public class DashboardServiceResult : ServiceResult
{
    public StudentCourseDashboard? Result { get; set; }

    public static DashboardServiceResult Fail(int statusCode, string error) =>
        new() { Succeeded = false, StatusCode = statusCode, Error = error };
}
