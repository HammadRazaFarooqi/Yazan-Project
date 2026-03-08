
namespace Domain.Models;

public class StudentCourseDashboard
{
    public IEnumerable<CourseProgress> Ongoing { get; set; } = [];
    public IEnumerable<CourseProgress> Completed { get; set; } = [];
}
