using Data.Entities;

namespace Data.Interfaces;

public interface IRefreshTokenRepository : IBaseRepository<RefreshTokenEntity, RefreshTokenEntity>
{
    // You can add any extra methods specific to refresh tokens if needed
    Task<RefreshTokenEntity?> GetByTokenAsync(string token);
    Task<IEnumerable<RefreshTokenEntity>> GetByUserIdAsync(string userId);
    new Task DeleteTokenAsync(RefreshTokenEntity token);
}