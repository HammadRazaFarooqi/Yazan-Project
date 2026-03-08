using Data.Entities;
using Domain.Extensions;
using Domain.DTOs.Forms.Adds;
using Domain.DTOs.Forms.Edits;
using Domain.Models;

namespace Business.Factories;

public static class LessonFactory
{
    // Create new LessonEntity from AddLessonFormData
    public static LessonEntity CreateFromAddLessonForm(AddLessonFormData form)
    {
        var entity = new LessonEntity
        {
            CourseId = form.CourseId,
            LessonTitle = form.LessonTitle,
            Description = form.Description,
            StartDate = form.StartDate.Date,
            EndDate = form.EndDate.Date,
            TimeLeft = form.TimeLeft.Date,
            CreatedAt = DateTime.UtcNow,
            Status = form.Status,
            IsDone = form.IsDone
        };

        // Handle publishing
        if (form.Status == 1) // Published
        {
            entity.PublishedAt = DateTime.UtcNow;
        }

        return entity;
    }

    // Update existing LessonEntity from EditLessonFormData
    public static void UpdateFromEditLessonForm(LessonEntity entity, EditLessonFormData form)
    {
        entity.LessonTitle = form.LessonTitle;
        entity.Description = form.Description;
        entity.StartDate = form.StartDate.Date;
        entity.EndDate = form.EndDate.Date;
        entity.TimeLeft = form.TimeLeft.Date;
        entity.IsDone = form.IsDone;

        // Handle publishing transition
        if (entity.Status == 0 && form.Status == 1)
        {
            entity.PublishedAt = DateTime.UtcNow;
        }

        entity.Status = form.Status;
    }

    // Map LessonEntity → Domain Model
    public static Lesson Create(LessonEntity entity)
    {
        return entity.MapTo<Lesson>();
    }
}