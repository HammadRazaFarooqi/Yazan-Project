using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public class RefreshTokenRepository(AppDbContext context)
    : BaseRepository<RefreshTokenEntity, RefreshTokenEntity>(context), IRefreshTokenRepository
{
    public async Task<RefreshTokenEntity?> GetByTokenAsync(string token)
    {
        return await Table.FirstOrDefaultAsync(t => t.Token == token);
    }
    
    public async Task<IEnumerable<RefreshTokenEntity>> GetByUserIdAsync(string userId)
    {
        return await Table.Where(t => t.UserId == userId).ToListAsync();
    }
    
    public new async Task DeleteTokenAsync(RefreshTokenEntity token)
    {
        Table.Remove(token);
        await Context.SaveChangesAsync();
    }
}