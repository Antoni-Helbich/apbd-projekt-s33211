using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using apbd_projekt_s33211.Entities;
using Microsoft.AspNetCore.Mvc;
using apbd_projekt_s33211.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

namespace apbd_projekt_s33211.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IUserService _users;

        public AuthController(IConfiguration config, IUserService users)
        {
            _config = config;
            _users = users;
        }

        public record LoginDto(string Username, string Password);
        public record TokensDto(string AccessToken, string RefreshToken);

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _users.AuthenticateAsync(dto.Username, dto.Password);
            if (user is null)
            {
                return Unauthorized();
            }

            var tokens = GenerateTokens(user);
            await _users.SaveRefreshTokenAsync(user.Id, tokens.RefreshToken);

            return Ok(tokens);
        }

        private TokensDto GenerateTokens(User user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.Username),
                new(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["JwtKey"]!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var jwt = new JwtSecurityToken(
                issuer: _config["JwtIssuer"], 
                audience: _config["JwtIssuer"], 
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: creds);

            var accessToken = new JwtSecurityTokenHandler().WriteToken(jwt);

            var refreshToken = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(64));

            return new TokensDto(accessToken, refreshToken);
        }
        
        public record RefreshDto(string RefreshToken);

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(RefreshDto dto)
        {
            var user = await _users.FindByRefreshTokenAsync(dto.RefreshToken);
            if (user is null)
            {
                return Unauthorized("Invalid refresh token.");
            }

            if (user.RefreshTokenExpiresAt < DateTime.UtcNow)
            {
                return Unauthorized("Refresh token has expired.");
            }

            var newTokens = GenerateTokens(user);
            await _users.SaveRefreshTokenAsync(user.Id, newTokens.RefreshToken);

            return Ok(newTokens);
        }
    }
    
    
}
