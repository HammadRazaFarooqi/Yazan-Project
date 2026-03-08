using Business.Models;
using Domain.DTOs.Forms;

namespace Business.Interfaces;

public interface ICourseProgressService
{
    Task<CourseProgressServiceResult> AssignAsync(string courseId, AssignCourseFormData formData);
    Task<CourseProgressServiceResult> ApproveAsync(string courseId, string studentId);
    Task<DashboardServiceResult> GetDashboardAsync(string studentId);
}
