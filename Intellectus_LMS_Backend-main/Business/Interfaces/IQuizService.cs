using Business.Models;
using Domain.DTOs.Quiz;

namespace Business.Interfaces;

public interface IQuizService
{
    Task<QuizServiceResult> CreateQuizQuestionAsync(CreateQuizQuestionRequest? request);
    Task<QuizServiceResult> GetQuizByLessonIdAsync(string lessonId);
    Task<QuizServiceResult> SubmitQuizAsync(QuizSubmitRequest? request, string userId);
}
