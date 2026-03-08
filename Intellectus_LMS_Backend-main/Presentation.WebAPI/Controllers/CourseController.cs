using Business.Interfaces;
using Business.Services;
using Domain.DTOs.Forms;
using Domain.DTOs.Forms.Adds;
using Domain.DTOs.Forms.Edits;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController(
    ICourseService service,
    ICourseParticipantsService participantsService,
    ICourseEnrollmentService courseEnrollmentService) : ControllerBase
{
    private readonly ICourseService _service = service;
    private readonly ICourseParticipantsService _participantsService = participantsService;
    private readonly ICourseEnrollmentService _courseEnrollmentService = courseEnrollmentService;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AddCourseFormData formData)
    {
        var result = await _service.CreateCourseAsync(formData);

        return result.Succeeded
            ? StatusCode(result.StatusCode, result.Result)
            : StatusCode(result.StatusCode, new { error = result.Error });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllCoursesAsync();

        return result.Succeeded
            ? Ok(result.Result) 
            : StatusCode(result.StatusCode, new { error = result.Error });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _service.GetCourseByIdAsync(id);

        return result.Succeeded
            ? Ok(result.Result)
            : StatusCode(result.StatusCode, new { error = result.Error });
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] EditCourseFormData formData)
    {
        var result = await _service.UpdateCourseAsync(formData);

        return result.Succeeded
            ? StatusCode(result.StatusCode, result.Result) 
            : StatusCode(result.StatusCode, new { error = result.Error });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var result = await _service.DeleteCourseAsync(id);

        return result.Succeeded
            ? StatusCode(result.StatusCode, result.Result) 
            : StatusCode(result.StatusCode, new { error = result.Error });
    }

    [HttpGet("{courseId}/participants/count")]
    public async Task<IActionResult> GetParticipantsCount(string courseId)
    {
        var result = await _participantsService.GetActiveCountAsync(courseId);

        return result.Succeeded
            ? Ok(new
            {
                courseId,
                activeParticipants = result.Count
            })
            : StatusCode(result.StatusCode, new { error = result.Error });
    }

    [HttpPost("{courseId}/participants")]
    public async Task<IActionResult> AssignParticipant(
    string courseId,
    AssignCourseFormData formData)
    {
        var result = await _courseEnrollmentService.AssignAsync(courseId, formData);

        return result.Succeeded
            ? StatusCode(result.StatusCode, result.Result)
            : StatusCode(result.StatusCode, new { error = result.Error });
    }

    [HttpGet("{courseId}/participants")]
    public async Task<IActionResult> GetParticipants(
    string courseId,
    [FromQuery] string? sort)
    {
        var result = await _participantsService.GetParticipantsAsync(courseId, sort);

        return result.Succeeded
            ? Ok(result.Result)
            : StatusCode(result.StatusCode, new { error = result.Error });
    }
}
