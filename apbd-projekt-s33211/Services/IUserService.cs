using apbd_projekt_s33211.Entities;

namespace apbd_projekt_s33211.Services;

public interface IUserService
{
    Task<User?> AuthenticateAsync(string username, string password);
    Task SaveRefreshTokenAsync(int userId, string refreshToken);
    Task<User?> FindByRefreshTokenAsync(string refreshToken);
}