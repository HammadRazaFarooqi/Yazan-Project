using Business.Interfaces;
using Business.Models;
using Data.Entities;
using Data.Interfaces;
using Domain.DTOs.Forms;
using Domain.Extensions;
using Domain.Models;

namespace Business.Services;

public class CourseProgressService(ICourseProgressRepository repo) : ICourseProgressService
{
    private readonly ICourseProgressRepository _repo = repo;

    private static bool IsValidId(string? id) => !string.IsNullOrWhiteSpace(id) && id.Length == 36;

    public async Task<CourseProgressServiceResult> AssignAsync(string courseId, AssignCourseFormData formData)
    {
        if (!IsValidId(courseId))
            return CourseProgressServiceResult.Fail(400, "Invalid courseId.");

        if (formData == null)
            return CourseProgressServiceResult.Fail(400, "Form data is null.");

        if (!IsValidId(formData.UserId))
            return CourseProgressServiceResult.Fail(400, "Invalid UserId.");

        var existsRes = await _repo.ExistsAsync(x =>
            x.CourseId == courseId && x.UserId == formData.UserId);

        if (!existsRes.Succeeded)
            return CourseProgressServiceResult.Fail(existsRes.StatusCode, existsRes.Error ?? "Could not validate assignment.");

        if (existsRes.Result)
            return CourseProgressServiceResult.Fail(409, "Course already assigned to student.");

        var entity = new CourseProgressEntity
        {
            CourseId = courseId,
            UserId = formData.UserId
        };

        entity.Assign();

        var addRes = await _repo.AddAsync(entity);

        if (!addRes.Succeeded || addRes.Result == null)
            return CourseProgressServiceResult.Fail(addRes.StatusCode, addRes.Error ?? "Failed to assign course.");

        return new CourseProgressServiceResult
        {
            Succeeded = true,
            StatusCode = 201,
            Result = new[] { addRes.Result.MapTo<CourseProgress>() }
        };
    }

    public async Task<CourseProgressServiceResult> ApproveAsync(string UserId, string courseId)
    {
        if (!IsValidId(UserId))
            return CourseProgressServiceResult.Fail(400, "Invalid UserId.");

        if (!IsValidId(courseId))
            return CourseProgressServiceResult.Fail(400, "Invalid courseId.");

        var entityRes = await _repo.GetEntityAsync(x =>
            x.UserId == UserId && x.CourseId == courseId);

        if (!entityRes.Succeeded || entityRes.Result == null)
            return CourseProgressServiceResult.Fail(404, "Progress not found.");

        entityRes.Result.Approve();

        var updateRes = await _repo.UpdateAsync(entityRes.Result);

        if (!updateRes.Succeeded)
            return CourseProgressServiceResult.Fail(updateRes.StatusCode, updateRes.Error ?? "Failed to approve progress.");

        return new CourseProgressServiceResult
        {
            Succeeded = true,
            StatusCode = 200,
            Result = new[] { entityRes.Result.MapTo<CourseProgress>() }
        };
    }

    public async Task<DashboardServiceResult> GetDashboardAsync(string UserId)
    {
        if (!IsValidId(UserId))
            return DashboardServiceResult.Fail(400, "Invalid UserId.");

        var ongoing = await _repo.GetAllAsync(where: x =>
            x.UserId == UserId && x.Status == "Ongoing");

        if (!ongoing.Succeeded)
            return DashboardServiceResult.Fail(ongoing.StatusCode, ongoing.Error ?? "Failed to load ongoing courses.");

        var completed = await _repo.GetAllAsync(
            where: x => x.UserId == UserId && x.Status == "Completed",
            orderByDecending: true,
            sortBy: x => x.CompletedAt ?? DateTime.MinValue
        );

        if (!completed.Succeeded)
            return DashboardServiceResult.Fail(completed.StatusCode, completed.Error ?? "Failed to load completed courses.");

        return new DashboardServiceResult
        {
            Succeeded = true,
            StatusCode = 200,
            Result = new StudentCourseDashboard
            {
                Ongoing = ongoing.Result ?? [],
                Completed = completed.Result ?? []
            }
        };
    }
}
