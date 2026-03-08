using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Data.Models;
using Domain.Models;

namespace Data.Repositories;

public class UserRepository(AppDbContext context) : BaseRepository<AppUser, User>(context), IUserRepository
{
    public async Task<int> GetUserCountAsync() => await CountAsync();
    
    public async Task<RepositoryResult<AppUser>> GetByEmailAsync(string email)
    {
        return await GetEntityAsync(u => u.Email != null && u.Email.ToLower() == email.ToLower());
    }
}