using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApplication5.DTOs;
using WebApplication5.Models;
using WebApplication5.Repositories;

namespace WebApplication5.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repository;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUserRepository repository,
        IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var existingUser =
            await _repository.GetByUsernameAsync(dto.Username);

        if (existingUser != null)
            throw new InvalidOperationException(
                "Username already exists.");

        var user = new User
        {
            Username = dto.Username,
            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "User"
        };

        await _repository.AddAsync(user);

        return GenerateToken(user);
    }

    
    
    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var user =
            await _repository.GetByUsernameAsync(dto.Username);

        if (user == null)
            return null;

        bool isPasswordValid =
            BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

        if (!isPasswordValid)
            return null;

        // Проверяем статус пользователя
        if (!user.IsActive)
            throw new UnauthorizedAccessException(
                "Ваша учётная запись отключена. Обратитесь к администратору."
            );

        return GenerateToken(user);
    }



    private AuthResponseDto GenerateToken(User user)
    {
        var secretKey =
            _configuration["JwtSettings:SecretKey"]!;

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()),

            new Claim(ClaimTypes.Name, user.Username),

            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["JwtSettings:Issuer"],
            audience: _configuration["JwtSettings:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(60),
            signingCredentials: credentials
        );

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler()
                .WriteToken(token),

            Username = user.Username,
            Role = user.Role
        };
    }
}
