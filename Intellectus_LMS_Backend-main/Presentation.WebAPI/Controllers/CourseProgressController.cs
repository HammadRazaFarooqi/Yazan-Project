using Business.Interfaces;
using Domain.DTOs.Forms;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseProgressController(ICourseProgressService service) : ControllerBase
{
    private readonly ICourseProgressService _service = service;

    [HttpPost("courses/{courseId}/assign")]
    public async Task<IActionResult> Assign([FromRoute] string courseId, [FromBody] AssignCourseFormData formData)
    {
        var result = await _service.AssignAsync(courseId, formData);

        if (!result.Succeeded)
            return StatusCode(result.StatusCode, new { error = result.Error });

        return StatusCode(result.StatusCode, result.Result);
    }

    [HttpPost("students/{studentId}/courses/{courseId}/approve")]
    public async Task<IActionResult> Approve([FromRoute] string studentId, [FromRoute] string courseId)
    {
        var result = await _service.ApproveAsync(studentId, courseId);

        if (!result.Succeeded)
            return StatusCode(result.StatusCode, new { error = result.Error });

        return StatusCode(result.StatusCode, result.Result);
    }

    [HttpGet("students/{studentId}/dashboard")]
    public async Task<IActionResult> GetDashboard([FromRoute] string studentId)
    {
        var result = await _service.GetDashboardAsync(studentId);

        if (!result.Succeeded)
            return StatusCode(result.StatusCode, new { error = result.Error });

        return Ok(result.Result);
    }
}
