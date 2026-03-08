using Business.Interfaces;
using Domain.DTOs.Quiz;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebAPI.Controllers;

[ApiController]
[Route("api/quiz")]
[Produces("application/json")]
public class QuizController(IQuizService quizService) : ControllerBase
{
    private readonly IQuizService _quizService = quizService;

    /// <summary>Create quiz question with options. Teachers only.</summary>
    [HttpPost("questions")]
    [ProducesResponseType(typeof(CreateQuizQuestionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateQuestion([FromBody] CreateQuizQuestionRequest request)
    {
        var result = await _quizService.CreateQuizQuestionAsync(request);
        return result.Succeeded ? StatusCode(result.StatusCode, result.Result) : StatusCode(result.StatusCode, new { error = result.Error });
    }

    /// <summary>Get quiz questions for a lesson. Options do NOT include IsCorrect.</summary>
    [HttpGet("{lessonId}")]
    [ProducesResponseType(typeof(QuizGetResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByLessonId([FromRoute] string lessonId)
    {
        var result = await _quizService.GetQuizByLessonIdAsync(lessonId);
        return result.Succeeded ? Ok(result.Result) : StatusCode(result.StatusCode, new { error = result.Error });
    }

    /// <summary>Submit quiz answers. If passed, lesson marked Completed.</summary>
    [HttpPost("submit")]
    [ProducesResponseType(typeof(QuizSubmitResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Submit([FromBody] QuizSubmitRequest request, [FromQuery] string? userId = null)
    {
        var uid = userId ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(uid))
            return StatusCode(401, new { error = "User must be authenticated or userId provided." });
        var result = await _quizService.SubmitQuizAsync(request, uid);
        return result.Succeeded ? Ok(result.Result) : StatusCode(result.StatusCode, new { error = result.Error });
    }
}
