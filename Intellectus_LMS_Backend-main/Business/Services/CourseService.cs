using Business.Interfaces;
using Business.Factories;
using Business.Models;
using Data.Interfaces;
using Domain.DTOs.Forms.Adds;
using Domain.DTOs.Forms.Edits;
using Domain.Extensions;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Business.Services;

public class CourseService(ICourseRepository courseRepository) : ICourseService
{
    private readonly ICourseRepository _courseRepository = courseRepository;

    private static bool IsValidId(string? id)
        => !string.IsNullOrWhiteSpace(id) && id.Length == 36;

    #region CRUD

        #region Create
            public async Task<CourseServiceResult> CreateCourseAsync(AddCourseFormData? formData)
            {
                if (formData == null)
                    return new CourseServiceResult { Succeeded = false, StatusCode = 400, Error = "Course form data is null." };

                if (string.IsNullOrWhiteSpace(formData.Name))
                    return new CourseServiceResult { Succeeded = false, StatusCode = 400, Error = "Name is required." };

                if (formData.EndDate < formData.StartDate)
                    return new CourseServiceResult { Succeeded = false, StatusCode = 400, Error = "EndDate cannot be before StartDate." };

                try
                {
                    // Begin transaction
                    await _courseRepository.BeginTransactionAsync();

                    var entity = CourseFactory.CreateFromAddCourseForm(formData);

                    var addResult = await _courseRepository.AddAsync(entity);

                    if (!addResult.Succeeded || addResult.Result == null)
                    {
                        await _courseRepository.RollbackTransactionAsync();
                        return new CourseServiceResult
                        {
                            Succeeded = false,
                            StatusCode = addResult.StatusCode,
                            Error = addResult.Error ?? "Failed to create course."
                        };
                    }

                    // Commit transaction
                    await _courseRepository.CommitTransactionAsync();

                    return new CourseServiceResult
                    {
                        Succeeded = true,
                        StatusCode = 201,
                        Result = new List<Course> { CourseFactory.Create(addResult.Result) }
                    };
                }
                catch (Exception ex)
                {
                    await _courseRepository.RollbackTransactionAsync();
                    return new CourseServiceResult { Succeeded = false, StatusCode = 500, Error = ex.Message };
                }
            }
        #endregion
            
        #region Read
            public async Task<CourseServiceResult> GetCourseByIdAsync(string courseId)
            {
                try
                {
                    if (!IsValidId(courseId))
                        return new CourseServiceResult { Succeeded = false, StatusCode = 400, Error = "Invalid course id." };

                    var repoResult = await _courseRepository.GetAsync(x => x.Id == courseId);

                    if (!repoResult.Succeeded || repoResult.Result == null)
                        return new CourseServiceResult { Succeeded = false, StatusCode = repoResult.StatusCode, Error = repoResult.Error ?? "Course not found." };

                    return new CourseServiceResult
                    {
                        Succeeded = true,
                        StatusCode = 200,
                        Result = new List<Course> { repoResult.Result.MapTo<Course>() }
                    };
                }
                catch (Exception ex)
                {
                    return new CourseServiceResult { Succeeded = false, StatusCode = 500, Error = ex.Message };
                }
            }

            public async Task<CourseServiceResult> GetAllCoursesAsync()
            {
                try
                {
                    var repoResult = await _courseRepository.GetAllAsync(
                        orderByDecending: true,
                        sortBy: x => EF.Property<DateTime>(x, "CreatedAt")
                    );

                    if (!repoResult.Succeeded || repoResult.Result == null)
                        return new CourseServiceResult { Succeeded = false, StatusCode = repoResult.StatusCode, Error = repoResult.Error ?? "Failed to load courses." };

                    return new CourseServiceResult
                    {
                        Succeeded = true,
                        StatusCode = 200,
                        Result = repoResult.Result.MapTo<List<Course>>() // Automapping
                    };
                }
                catch (Exception ex)
                {
                    return new CourseServiceResult { Succeeded = false, StatusCode = 500, Error = ex.Message };
                }
            }
        #endregion

        #region Update
            public async Task<CourseServiceResult> UpdateCourseAsync(EditCourseFormData? formData)
            {
                if (formData == null)
                    return new CourseServiceResult { Succeeded = false, StatusCode = 400, Error = "Course form data is null." };

                if (!IsValidId(formData.Id))
                    return new CourseServiceResult { Succeeded = false, StatusCode = 400, Error = "Invalid course id." };

                if (string.IsNullOrWhiteSpace(formData.Name))
                    return new CourseServiceResult { Succeeded = false, StatusCode = 400, Error = "Name is required." };

                if (formData.EndDate < formData.StartDate)
                    return new CourseServiceResult { Succeeded = false, StatusCode = 400, Error = "EndDate cannot be before StartDate." };

                try
                {
                    // Begin transaction
                    await _courseRepository.BeginTransactionAsync();

                    var entityResult = await _courseRepository.GetEntityAsync(x => x.Id == formData.Id);

                    if (!entityResult.Succeeded || entityResult.Result == null)
                    {
                        await _courseRepository.RollbackTransactionAsync();
                        return new CourseServiceResult { Succeeded = false, StatusCode = 404, Error = "Course not found." };
                    }

                    var entity = entityResult.Result;

                    // Update entity using factory
                    CourseFactory.UpdateFromEditCourseForm(entity, formData);

                    var updateResult = await _courseRepository.UpdateAsync(entity);

                    if (!updateResult.Succeeded)
                    {
                        await _courseRepository.RollbackTransactionAsync();
                        return new CourseServiceResult
                        {
                            Succeeded = false,
                            StatusCode = updateResult.StatusCode,
                            Error = updateResult.Error ?? "Failed to update course."
                        };
                    }

                    // Commit transaction
                    await _courseRepository.CommitTransactionAsync();

                    return new CourseServiceResult
                    {
                        Succeeded = true,
                        StatusCode = 200,
                        Result = new List<Course> { CourseFactory.Create(entity) }
                    };
                }
                catch (Exception ex)
                {
                    await _courseRepository.RollbackTransactionAsync();
                    return new CourseServiceResult { Succeeded = false, StatusCode = 500, Error = ex.Message };
                }
            }
        #endregion

        #region Delete
            public async Task<CourseServiceResult> DeleteCourseAsync(string courseId)
            {
                if (!IsValidId(courseId))
                    return new CourseServiceResult { Succeeded = false, StatusCode = 400, Error = "Invalid course id." };

                try
                {
                    // Begin transaction
                    await _courseRepository.BeginTransactionAsync();

                    var entityResult = await _courseRepository.GetEntityAsync(x => x.Id == courseId);

                    if (!entityResult.Succeeded || entityResult.Result == null)
                    {
                        await _courseRepository.RollbackTransactionAsync();
                        return new CourseServiceResult { Succeeded = false, StatusCode = 404, Error = "Course not found." };
                    }

                    var deleteResult = await _courseRepository.DeleteAsync(entityResult.Result);

                    if (!deleteResult.Succeeded)
                    {
                        await _courseRepository.RollbackTransactionAsync();
                        return new CourseServiceResult
                        {
                            Succeeded = false,
                            StatusCode = deleteResult.StatusCode,
                            Error = deleteResult.Error ?? "Failed to delete course."
                        };
                    }

                    // Commit transaction
                    await _courseRepository.CommitTransactionAsync();

                    return new CourseServiceResult
                    {
                        Succeeded = true,
                        StatusCode = 200,
                        Result = new List<Course> { CourseFactory.Create(entityResult.Result) }
                    };
                }
                catch (Exception ex)
                {
                    await _courseRepository.RollbackTransactionAsync();
                    return new CourseServiceResult { Succeeded = false, StatusCode = 500, Error = ex.Message };
                }
            }
        #endregion
    #endregion
}