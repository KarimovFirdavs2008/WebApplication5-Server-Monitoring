using WebApplication5.DTOs;
using WebApplication5.Models;
using WebApplication5.Repositories;

namespace WebApplication5.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var users = await _repository.GetAllAsync();

        return users.Select(u => new UserDto
        {
            Id = u.Id,
            Username = u.Username,
            Role = u.Role,
            IsActive = u.IsActive
        }).ToList();
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _repository.GetByIdAsync(id);

        if (user == null)
            return null;

        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role,
            IsActive = user.IsActive
        };
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto)
    {
        var existingUser =
            await _repository.GetByUsernameAsync(dto.Username);

        if (existingUser != null)
            throw new InvalidOperationException("Username already exists.");

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "User"
        };

        await _repository.AddAsync(user);

        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await _repository.GetByIdAsync(id);

        if (user == null)
            return false;

        var existingUser =
            await _repository.GetByUsernameAsync(dto.Username);

        if (existingUser != null && existingUser.Id != id)
            throw new InvalidOperationException("Username already exists.");
        
        // Смену роли разрешай только администраторам.
        user.Username = dto.Username;

        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            user.PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(dto.Password);
        }

        await _repository.UpdateAsync(user);

        return true;
    }
    
    
    public async Task<bool> UpdateStatusAsync(
        int id,
        UpdateUserStatusDto dto)
    {
        var user = await _repository.GetByIdAsync(id);

        if (user == null)
            return false;

        user.IsActive = dto.IsActive;

        await _repository.UpdateAsync(user);

        return true;
    }
    
    
    public async Task<bool> UpdateRoleAsync(
        int id,
        UpdateUserRoleDto dto)
    {
        var user = await _repository.GetByIdAsync(id);

        if (user == null)
            return false;

        if (dto.Role != "Admin" && dto.Role != "User")
            throw new ArgumentException("Допустимые роли: Admin или User.");

        user.Role = dto.Role;

        await _repository.UpdateAsync(user);

        return true;
    }

    
    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _repository.GetByIdAsync(id);

        if (user == null)
            return false;

        await _repository.DeleteAsync(user);

        return true;
    }
}
