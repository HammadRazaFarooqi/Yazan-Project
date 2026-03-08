using Business.Models;
using Domain.DTOs.Forms.Adds;
using Domain.DTOs.Forms.Edits;

namespace Business.Interfaces;

public interface ILessonService
{


    Task<LessonServiceResult> CreateLessonAsync(AddLessonFormData formData);
    Task<LessonServiceResult> UpdateLessonAsync(EditLessonFormData formData);
    Task<LessonServiceResult> DeleteLessonAsync(string lessonId);
    Task<LessonServiceResult> GetLessonByIdAsync(string lessonId);

    Task<LessonServiceResult> GetAllLessonsByCourseIdAsync(string courseId);
    Task<LessonServiceResult> GetAllLessonsByCourseIdAsStudentAsync(string courseId);



}