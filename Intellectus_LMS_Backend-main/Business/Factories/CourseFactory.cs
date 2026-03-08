using Data.Entities;
using Domain.DTOs.Forms.Adds;
using Domain.DTOs.Forms.Edits;
using Domain.Models;
using Domain.Extensions;
using System;

namespace Business.Factories;

public static class CourseFactory
{
    // Create a new CourseEntity from AddCourseFormData
    public static CourseEntity CreateFromAddCourseForm(AddCourseFormData form)
    {
        var entity = new CourseEntity
        {
            Name = form.Name.Trim(),
            StartDate = form.StartDate.Date,
            EndDate = form.EndDate.Date,
            CreatedAt = DateTime.UtcNow
        };
        return entity;
    }

    // Update existing CourseEntity from EditCourseFormData
    public static void UpdateFromEditCourseForm(CourseEntity entity, EditCourseFormData form)
    {
        entity.Name = form.Name.Trim();
        entity.StartDate = form.StartDate.Date;
        entity.EndDate = form.EndDate.Date;
    }

    // Map CourseEntity → Domain Model
    public static Course Create(CourseEntity entity)
    {
        return entity.MapTo<Course>(); // uses MappExtensions
    }
}