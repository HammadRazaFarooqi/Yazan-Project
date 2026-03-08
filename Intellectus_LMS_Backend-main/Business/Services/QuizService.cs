using Business.Interfaces;
using Business.Models;
using Data.Entities;
using Data.Interfaces;
using Domain.DTOs.Quiz;

namespace Business.Services;

public class QuizService(IQuizQuestionRepository quizRepo, ILessonProgressRepository lessonProgressRepo, ILessonRepository lessonRepo) : IQuizService
{
    private const int SingleChoice = 0;
    private const int MultipleChoice = 1;

    public async Task<QuizServiceResult> CreateQuizQuestionAsync(CreateQuizQuestionRequest? request)
    {
        if (request == null)
            return new QuizServiceResult { Succeeded = false, StatusCode = 400, Error = "Request is null." };
        if (string.IsNullOrWhiteSpace(request.LessonId) || request.LessonId.Length != 36)
            return new QuizServiceResult { Succeeded = false, StatusCode = 400, Error = "Invalid LessonId." };
        if (string.IsNullOrWhiteSpace(request.QuestionText))
            return new QuizServiceResult { Succeeded = false, StatusCode = 400, Error = "QuestionText is required." };
        if (request.QuestionType != SingleChoice && request.QuestionType != MultipleChoice)
            return new QuizServiceResult { Succeeded = false, StatusCode = 400, Error = "QuestionType must be 0 or 1." };

        var correctCount = request.Options?.Count(o => o.IsCorrect) ?? 0;
        if (correctCount == 0)
            return new QuizServiceResult { Succeeded = false, StatusCode = 400, Error = "At least one option must be correct." };
        if (request.QuestionType == SingleChoice && correctCount > 1)
            return new QuizServiceResult { Succeeded = false, StatusCode = 400, Error = "SingleChoice must have exactly one correct option." };
        if (request.Options == null || request.Options.Count == 0)
            return new QuizServiceResult { Succeeded = false, StatusCode = 400, Error = "At least one option required." };

        var lessonResult = await lessonRepo.GetEntityAsync(l => l.Id == request.LessonId);
        if (!lessonResult.Succeeded || lessonResult.Result == null)
            return new QuizServiceResult { Succeeded = false, StatusCode = 404, Error = "Lesson not found." };

        try
        {
            var entity = new QuizQuestionEntity
            {
                LessonId = request.LessonId,
                QuestionText = request.QuestionText,
                QuestionType = request.QuestionType,
                Order = request.Order
            };
            int order = 0;
            foreach (var opt in request.Options)
            {
                entity.Options.Add(new QuizOptionEntity
                {
                    OptionText = opt.OptionText,
                    IsCorrect = opt.IsCorrect,
                    Order = opt.Order > 0 ? opt.Order : order++
                });
            }
            var added = await quizRepo.AddAsync(entity);
            var response = new CreateQuizQuestionResponse
            {
                Id = added.Id,
                LessonId = added.LessonId,
                QuestionText = added.QuestionText,
                QuestionType = added.QuestionType,
                Order = added.Order,
                Options = added.Options.Select(o => new QuizOptionResponse { Id = o.Id, OptionText = o.OptionText, IsCorrect = o.IsCorrect, Order = o.Order }).OrderBy(o => o.Order).ToList()
            };
            return new QuizServiceResult { Succeeded = true, StatusCode = 201, Result = response };
        }
        catch (Exception ex)
        {
            return new QuizServiceResult { Succeeded = false, StatusCode = 500, Error = ex.Message };
        }
    }

    public async Task<QuizServiceResult> GetQuizByLessonIdAsync(string lessonId)
    {
        if (string.IsNullOrWhiteSpace(lessonId) || lessonId.Length != 36)
            return new QuizServiceResult { Succeeded = false, StatusCode = 400, Error = "Invalid lessonId." };
        var lessonResult = await lessonRepo.GetEntityAsync(l => l.Id == lessonId);
        if (!lessonResult.Succeeded || lessonResult.Result == null)
            return new QuizServiceResult { Succeeded = false, StatusCode = 404, Error = "Lesson not found." };
        var questions = await quizRepo.GetByLessonIdWithOptionsAsync(lessonId);
        var response = new QuizGetResponse
        {
            Questions = questions.Select(q => new QuizQuestionDto
            {
                Id = q.Id,
                QuestionText = q.QuestionText,
                QuestionType = q.QuestionType,
                Order = q.Order,
                Options = q.Options.Select(o => new QuizOptionDto { Id = o.Id, OptionText = o.OptionText, Order = o.Order }).OrderBy(o => o.Order).ToList()
            }).OrderBy(q => q.Order).ToList()
        };
        return new QuizServiceResult { Succeeded = true, StatusCode = 200, Result = response };
    }

    public async Task<QuizServiceResult> SubmitQuizAsync(QuizSubmitRequest? request, string userId)
    {
        if (request == null)
            return new QuizServiceResult { Succeeded = false, StatusCode = 400, Error = "Request is null." };
        if (string.IsNullOrWhiteSpace(userId) || userId.Length != 36)
            return new QuizServiceResult { Succeeded = false, StatusCode = 400, Error = "Invalid userId." };
        if (string.IsNullOrWhiteSpace(request.LessonId) || request.LessonId.Length != 36)
            return new QuizServiceResult { Succeeded = false, StatusCode = 400, Error = "Invalid LessonId." };
        if (request.Answers == null || request.Answers.Count == 0)
            return new QuizServiceResult { Succeeded = false, StatusCode = 400, Error = "At least one answer required." };

        var lessonResult = await lessonRepo.GetEntityAsync(l => l.Id == request.LessonId);
        if (!lessonResult.Succeeded || lessonResult.Result == null)
            return new QuizServiceResult { Succeeded = false, StatusCode = 404, Error = "Lesson not found." };

        var questions = (await quizRepo.GetByLessonIdWithOptionsAsync(request.LessonId)).ToList();
        if (questions.Count == 0)
            return new QuizServiceResult { Succeeded = false, StatusCode = 404, Error = "No quiz questions for this lesson." };

        var questionIds = questions.Select(q => q.Id).ToHashSet();
        var answeredIds = request.Answers.Select(a => a.QuestionId).ToHashSet();
        if (!questionIds.SetEquals(answeredIds))
            return new QuizServiceResult { Succeeded = false, StatusCode = 400, Error = "All questions must be answered." };

        var questionMap = questions.ToDictionary(q => q.Id);
        var passed = true;
        foreach (var answer in request.Answers)
        {
            if (!questionMap.TryGetValue(answer.QuestionId, out var qEntity))
                return new QuizServiceResult { Succeeded = false, StatusCode = 400, Error = $"Unknown question: {answer.QuestionId}." };
            var correctIds = qEntity.Options.Where(o => o.IsCorrect).Select(o => o.Id).ToHashSet();
            var selectedIds = answer.SelectedOptionIds?.Where(id => !string.IsNullOrWhiteSpace(id)).ToHashSet() ?? new HashSet<string>();
            if (qEntity.QuestionType == SingleChoice)
            {
                if (selectedIds.Count != 1 || !correctIds.Contains(selectedIds.First())) { passed = false; break; }
            }
            else
            {
                if (selectedIds.Count != correctIds.Count || !selectedIds.SetEquals(correctIds)) { passed = false; break; }
            }
        }

        var attempt = new QuizAttemptEntity { UserId = userId, LessonId = request.LessonId, SubmittedAt = DateTime.UtcNow, Passed = passed };
        await quizRepo.AddAttemptAsync(attempt);
        var answerEntities = new List<StudentQuizAnswerEntity>();
        foreach (var a in request.Answers.Where(a => a.SelectedOptionIds != null))
        {
            foreach (var optId in a.SelectedOptionIds!.Where(id => !string.IsNullOrWhiteSpace(id)))
                answerEntities.Add(new StudentQuizAnswerEntity { QuizAttemptId = attempt.Id, QuizQuestionId = a.QuestionId, QuizOptionId = optId });
        }
        if (answerEntities.Count > 0)
            await quizRepo.AddAnswersAsync(answerEntities);

        if (passed)
        {
            var progress = await lessonProgressRepo.FindByUserAndLessonAsync(userId, request.LessonId);
            if (progress != null)
            {
                progress.MarkCompleted();
                await lessonProgressRepo.UpdateAsync(progress);
            }
            else
            {
                var newProgress = new LessonProgressEntity { UserId = userId, LessonId = request.LessonId };
                newProgress.MarkCompleted();
                await lessonProgressRepo.AddAsync(newProgress);
            }
        }

        return new QuizServiceResult
        {
            Succeeded = true,
            StatusCode = 200,
            Result = new QuizSubmitResponse
            {
                Passed = passed,
                Message = passed ? "Quiz passed. Lesson marked completed." : "Quiz not passed. Some answers incorrect.",
                LessonStatus = passed ? "Completed" : "Ongoing"
            }
        };
    }
}
