using Business.Models;
using Domain.DTOs.Forms;

namespace Business.Interfaces;

public interface ICourseEnrollmentService
{
    Task<CourseEnrollmentServiceResult> AssignAsync(string courseId, AssignCourseFormData formData);
}