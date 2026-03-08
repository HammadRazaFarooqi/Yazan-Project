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

public class LessonService(ILessonRepository lessonRepository) : ILessonService
{
    private readonly ILessonRepository _lessonRepository = lessonRepository;

    #region CRUD

        #region Create
            public async Task<LessonServiceResult> CreateLessonAsync(AddLessonFormData? formData)
            {
                if (formData == null)
                    return new LessonServiceResult { Succeeded = false, StatusCode = 400, Error = "Lesson form data is null." };

                if (string.IsNullOrWhiteSpace(formData.LessonTitle))
                    return new LessonServiceResult { Succeeded = false, StatusCode = 400, Error = "Lesson title is required." };

                if (formData.EndDate < formData.StartDate)
                    return new LessonServiceResult { Succeeded = false, StatusCode = 400, Error = "EndDate cannot be before StartDate." };

                try
                {
                    // Begin transaction
                    await _lessonRepository.BeginTransactionAsync();

                    var entity = LessonFactory.CreateFromAddLessonForm(formData);

                    if (formData.Status == 1)
                        entity.PublishedAt = DateTime.UtcNow;

                    var addResult = await _lessonRepository.AddAsync(entity);

                    if (!addResult.Succeeded || addResult.Result == null)
                    {
                        await _lessonRepository.RollbackTransactionAsync();
                        return new LessonServiceResult { Succeeded = false, StatusCode = addResult.StatusCode, Error = addResult.Error ?? "Failed to create lesson." };
                    }

                    // Commit transaction
                    await _lessonRepository.CommitTransactionAsync();

                    return new LessonServiceResult
                    {
                        Succeeded = true,
                        StatusCode = 201,
                        Result = new List<Lesson> { LessonFactory.Create(addResult.Result) }
                    };
                }
                catch (Exception ex)
                {
                    await _lessonRepository.RollbackTransactionAsync();
                    return new LessonServiceResult { Succeeded = false, StatusCode = 500, Error = ex.Message };
                }
            }
        #endregion
        
        #region Read
            public async Task<LessonServiceResult> GetLessonByIdAsync(string lessonId)
            {
                try
                {
                    if (!IsValidId(lessonId))
                        return new LessonServiceResult { Succeeded = false, StatusCode = 400, Error = "Invalid lesson id." };

                    var repoResult = await _lessonRepository.GetAsync(x => x.Id == lessonId);

                    if (!repoResult.Succeeded || repoResult.Result == null)
                        return new LessonServiceResult { Succeeded = false, StatusCode = repoResult.StatusCode, Error = repoResult.Error ?? "Lesson not found." };

                    if (CheckLastLesson(lessonId, repoResult.Result.CourseId))
                    {
                        return new LessonServiceResult
                        {
                            Succeeded = true,
                            StatusCode = 200,
                            Result = new List<Lesson> { repoResult.Result.MapTo<Lesson>() } // reflection mapping
                        };
                    }

                    return new LessonServiceResult
                    {
                        Succeeded = false,
                        StatusCode = 403,
                        Error = "Previous lesson is not completed yet."
                    };
                }
                catch (Exception ex)
                {
                    return new LessonServiceResult { Succeeded = false, StatusCode = 500, Error = ex.Message };
                }
            }

            public async Task<LessonServiceResult> GetAllLessonsByCourseIdAsync(string courseId)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(courseId))
                        return new LessonServiceResult
                        {
                            Succeeded = false,
                            StatusCode = 400,
                            Error = "CourseId is required."
                        };

                    var repoResult = await _lessonRepository.GetAllAsync(
                        where: x => x.CourseId == courseId,
                        orderByDecending: true,
                        sortBy: x => EF.Property<DateTime>(x, "CreatedAt")
                    );

                    if (!repoResult.Succeeded || repoResult.Result == null)
                        return new LessonServiceResult
                        {
                            Succeeded = false,
                            StatusCode = repoResult.StatusCode,
                            Error = repoResult.Error ?? "Failed to load lessons."
                        };

                    return new LessonServiceResult
                    {
                        Succeeded = true,
                        StatusCode = 200,
                        Result = repoResult.Result.Select(e => e.MapTo<Lesson>()).ToList()
                    };
                }
                catch (Exception ex)
                {
                    return new LessonServiceResult
                    {
                        Succeeded = false,
                        StatusCode = 500,
                        Error = ex.Message
                    };
                }
            }

            public async Task<LessonServiceResult> GetAllLessonsByCourseIdAsStudentAsync(string courseId)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(courseId))
                        return new LessonServiceResult
                        {
                            Succeeded = false,
                            StatusCode = 400,
                            Error = "CourseId is required."
                        };

                    var repoResult = await _lessonRepository.GetAllAsync(
                        where: x => x.CourseId == courseId && x.Status == 1,
                        orderByDecending: true,
                        sortBy: x => EF.Property<DateTime>(x, "CreatedAt")
                    );

                    if (!repoResult.Succeeded || repoResult.Result == null)
                        return new LessonServiceResult
                        {
                            Succeeded = false,
                            StatusCode = repoResult.StatusCode,
                            Error = repoResult.Error ?? "Failed to load lessons."
                        };

                    return new LessonServiceResult
                    {
                        Succeeded = true,
                        StatusCode = 200,
                        Result = repoResult.Result.Select(e => e.MapTo<Lesson>()).ToList() // map each entity
                    };
                }
                catch (Exception ex)
                {
                    return new LessonServiceResult
                    {
                        Succeeded = false,
                        StatusCode = 500,
                        Error = ex.Message
                    };
                }
            }
        #endregion

        #region Update
            public async Task<LessonServiceResult> UpdateLessonAsync(EditLessonFormData? formData)
            {
                if (formData == null)
                    return new LessonServiceResult { Succeeded = false, StatusCode = 400, Error = "Lesson form data is null." };

                if (!IsValidId(formData.Id))
                    return new LessonServiceResult { Succeeded = false, StatusCode = 400, Error = "Invalid lesson id." };

                if (string.IsNullOrWhiteSpace(formData.LessonTitle))
                    return new LessonServiceResult { Succeeded = false, StatusCode = 400, Error = "LessonTitle is required." };

                if (string.IsNullOrWhiteSpace(formData.Description))
                    return new LessonServiceResult { Succeeded = false, StatusCode = 400, Error = "Description is required." };

                if (formData.EndDate < formData.StartDate)
                    return new LessonServiceResult { Succeeded = false, StatusCode = 400, Error = "EndDate cannot be before StartDate." };

                try
                {
                    // Begin transaction
                    await _lessonRepository.BeginTransactionAsync();

                    var entityResult = await _lessonRepository.GetEntityAsync(x => x.Id == formData.Id);

                    if (!entityResult.Succeeded || entityResult.Result == null)
                    {
                        await _lessonRepository.RollbackTransactionAsync();
                        return new LessonServiceResult { Succeeded = false, StatusCode = 404, Error = "Lesson not found." };
                    }

                    var entity = entityResult.Result;

                    // Update entity using factory
                    LessonFactory.UpdateFromEditLessonForm(entity, formData);

                    var updateResult = await _lessonRepository.UpdateAsync(entity);

                    if (!updateResult.Succeeded)
                    {
                        await _lessonRepository.RollbackTransactionAsync();
                        return new LessonServiceResult
                        {
                            Succeeded = false,
                            StatusCode = updateResult.StatusCode,
                            Error = updateResult.Error ?? "Failed to update lesson."
                        };
                    }

                    // Commit transaction
                    await _lessonRepository.CommitTransactionAsync();

                    // Map entity → model
                    return new LessonServiceResult
                    {
                        Succeeded = true,
                        StatusCode = 200,
                        Result = new List<Lesson> { entity.MapTo<Lesson>() }
                    };
                }
                catch (Exception ex)
                {
                    await _lessonRepository.RollbackTransactionAsync();
                    return new LessonServiceResult
                    {
                        Succeeded = false,
                        StatusCode = 500,
                        Error = ex.Message
                    };
                }
            }
        #endregion

        #region Delete
            public async Task<LessonServiceResult> DeleteLessonAsync(string lessonId)
            {
                if (!IsValidId(lessonId))
                    return new LessonServiceResult { Succeeded = false, StatusCode = 400, Error = "Invalid lesson id." };

                try
                {
                    // Begin transaction
                    await _lessonRepository.BeginTransactionAsync();

                    var entityResult = await _lessonRepository.GetEntityAsync(x => x.Id == lessonId);

                    if (!entityResult.Succeeded || entityResult.Result == null)
                    {
                        await _lessonRepository.RollbackTransactionAsync();
                        return new LessonServiceResult { Succeeded = false, StatusCode = 404, Error = "Lesson not found." };
                    }

                    var entity = entityResult.Result;

                    var deleteResult = await _lessonRepository.DeleteAsync(entity);

                    if (!deleteResult.Succeeded)
                    {
                        await _lessonRepository.RollbackTransactionAsync();
                        return new LessonServiceResult { Succeeded = false, StatusCode = deleteResult.StatusCode, Error = deleteResult.Error ?? "Failed to delete lesson." };
                    }

                    // Commit transaction
                    await _lessonRepository.CommitTransactionAsync();

                    return new LessonServiceResult
                    {
                        Succeeded = true,
                        StatusCode = 200,
                        Result = new List<Lesson> { entity.MapTo<Lesson>() }
                    };
                }
                catch (Exception ex)
                {
                    await _lessonRepository.RollbackTransactionAsync();
                    return new LessonServiceResult { Succeeded = false, StatusCode = 500, Error = ex.Message };
                }
            }
        #endregion
    #endregion
    
    
    #region IsDone Check

        private static bool IsValidId(string? id)
            => !string.IsNullOrWhiteSpace(id) && id.Length == 36;

        private bool CheckLastLesson(string lessonId, string courseId)
        {
            var response = GetAllLessonsByCourseIdAsync(courseId);
            var lessons = response.Result.Result!.ToList();
            int i = 0;

            foreach (var lesson in lessons)
            {
                if (lesson.Id == lessonId)
                {
                    if (i == 0) return true;
                    return lessons[i - 1].IsDone;
                }
                i++;
            }
            return false;
        }

    #endregion
}