using Data.Entities;
using Data.Models;
using Domain.Models;

namespace Data.Interfaces;

public interface IUserRepository : IBaseRepository<AppUser, User>
{
    Task<int> GetUserCountAsync();
    Task<RepositoryResult<AppUser>> GetByEmailAsync(string email);
}