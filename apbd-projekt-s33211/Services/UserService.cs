namespace apbd_projekt_s33211.Services;
using Microsoft.EntityFrameworkCore;
using Data;
using Entities;

public class UserService : IUserService
{
    private readonly AppDbContext _dbContext;

    public UserService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<User?> AuthenticateAsync(string username, string password)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Username == username);

        if (user is null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return null;

        return user;
    }

    public async Task SaveRefreshTokenAsync(int userId, string refreshToken)
    {
        var user = await _dbContext.Users.FindAsync(userId);
        if (user is null) return;

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<User?> FindByRefreshTokenAsync(string refreshToken)
    {
        return await _dbContext.Users
            .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
    }
}