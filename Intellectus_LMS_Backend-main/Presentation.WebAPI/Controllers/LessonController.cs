using Business.Interfaces;
using Domain.DTOs.Forms.Adds;
using Domain.DTOs.Forms.Edits;
using Microsoft.AspNetCore.Mvc;


namespace Presentation.WebAPI.Controllers;

[ApiController]
[Route("api/Courses/{courseId:guid}/lessons")]
public class LessonController(ILessonService service) : ControllerBase
{

    private readonly ILessonService _service = service;


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AddLessonFormData formData)
    {
        var result = await _service.CreateLessonAsync(formData);

        return result.Succeeded
            ? StatusCode(result.StatusCode, result.Result)
            : StatusCode(result.StatusCode, new { error = result.Error });
    }


    [HttpGet]
    public async Task<IActionResult> GetAllByCourseId(string courseId)
    {
        var result = await _service.GetAllLessonsByCourseIdAsync(courseId);

        return result.Succeeded
            ? Ok(result.Result)
            : StatusCode(result.StatusCode, new { error = result.Error });
    }


    [HttpGet("student")]
    public async Task<IActionResult> GetAllByCourseIdAsStudent(string courseId)
    {
        var result = await _service.GetAllLessonsByCourseIdAsStudentAsync(courseId);

        return result.Succeeded
            ? Ok(result.Result)
            : StatusCode(result.StatusCode, new { error = result.Error });
    }


    [HttpGet("{lessonId}")]
    public async Task<IActionResult> GetByLessonId(string lessonId)
    {
        var result = await _service.GetLessonByIdAsync(lessonId);

        return result.Succeeded
            ? Ok(result.Result)
            : StatusCode(result.StatusCode, new { error = result.Error });

    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] EditLessonFormData formData)
    {
        var result = await _service.UpdateLessonAsync(formData);

        return result.Succeeded
            ? StatusCode(result.StatusCode, result.Result)
            : StatusCode(result.StatusCode, new { error = result.Error });
    }


    [HttpDelete("{lessonId}")]
    public async Task<IActionResult> Delete(string lessonId)
    {
        var result = await _service.DeleteLessonAsync(lessonId);

        return result.Succeeded
            ? StatusCode(result.StatusCode, result.Result)
            : StatusCode(result.StatusCode, new { error = result.Error });
    }
}
