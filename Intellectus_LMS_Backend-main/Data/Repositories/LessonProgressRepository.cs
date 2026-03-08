using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public class LessonProgressRepository(AppDbContext context) : ILessonProgressRepository
{
    private readonly AppDbContext _context = context;

    public async Task<LessonProgressEntity?> FindByUserAndLessonAsync(string userId, string lessonId)
    {
        return await _context.LessonProgress
            .FirstOrDefaultAsync(lp => lp.UserId == userId && lp.LessonId == lessonId);
    }

    public async Task<LessonProgressEntity> AddAsync(LessonProgressEntity entity)
    {
        await _context.LessonProgress.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(LessonProgressEntity entity)
    {
        _context.LessonProgress.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return true;
    }
}
