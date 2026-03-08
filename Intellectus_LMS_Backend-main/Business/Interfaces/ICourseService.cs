using Business.Models;
using Domain.DTOs.Forms.Adds;
using Domain.DTOs.Forms.Edits;

namespace Business.Interfaces;

public interface ICourseService
{
    Task<CourseServiceResult> CreateCourseAsync(AddCourseFormData formData);
    Task<CourseServiceResult> UpdateCourseAsync(EditCourseFormData formData);
    Task<CourseServiceResult> DeleteCourseAsync(string courseId);

    Task<CourseServiceResult> GetCourseByIdAsync(string courseId);
    Task<CourseServiceResult> GetAllCoursesAsync();
}
