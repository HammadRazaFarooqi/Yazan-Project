using Business.Interfaces;
using Business.Models;
using Data.Entities;
using Data.Interfaces;
using Domain.DTOs.Forms;
using Domain.Extensions;
using Domain.Models;

namespace Business.Services;

public class CourseEnrollmentService(
    ICourseRepository courseRepo,
    IUserRepository userRepo,
    ICourseEnrollmentRepository enrollmentRepo,
    ICourseProgressRepository progressRepo)
    : ICourseEnrollmentService
{
    private static bool IsValidId(string? id)
        => !string.IsNullOrWhiteSpace(id) && id.Length == 36;

    public async Task<CourseEnrollmentServiceResult> AssignAsync(string courseId, AssignCourseFormData formData)
    {
        if (!IsValidId(courseId))
            return CourseEnrollmentServiceResult.Fail(400, "Invalid courseId.");

        if (formData is null || !IsValidId(formData.UserId))
            return CourseEnrollmentServiceResult.Fail(400, "Invalid userId.");

        var courseRes = await courseRepo.GetEntityAsync(x => x.Id == courseId);
        if (!courseRes.Succeeded || courseRes.Result is null)
            return CourseEnrollmentServiceResult.Fail(404, "Course not found.");

        var userRes = await userRepo.GetEntityAsync(x => x.Id == formData.UserId);
        if (!userRes.Succeeded || userRes.Result is null)
            return CourseEnrollmentServiceResult.Fail(404, "User not found.");

        var existingRes = await enrollmentRepo.FindEntityAsync(x =>
            x.CourseId == courseId && x.UserId == formData.UserId);

        CourseEnrollmentEntity entity;

        if (existingRes.Succeeded && existingRes.Result != null)
        {
            entity = existingRes.Result;

            if (!entity.IsActive)
            {
                entity.IsActive = true;
                entity.UnenrolledAt = null;
                await enrollmentRepo.UpdateAsync(entity);
            }
        }
        else
        {
            entity = new CourseEnrollmentEntity
            {
                CourseId = courseId,
                UserId = formData.UserId,
                IsActive = true,
                EnrolledAt = DateTime.UtcNow
            };

            await enrollmentRepo.AddAsync(entity);
        }

        var progressRes = await progressRepo.FindEntityAsync(x =>
            x.CourseId == courseId && x.UserId == formData.UserId);

        if (!progressRes.Succeeded || progressRes.Result == null)
        {
            var progress = new CourseProgressEntity
            {
                CourseId = courseId,
                UserId = formData.UserId
            };

            progress.Assign();
            await progressRepo.AddAsync(progress);
        }

        return new CourseEnrollmentServiceResult
        {
            Succeeded = true,
            StatusCode = 201,
            Result = entity.MapTo<CourseEnrollment>()
        };
    }
}