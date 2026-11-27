using WebApplication5.DTOs;

namespace WebApplication5.Services;

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();

    Task<UserDto?> GetByIdAsync(int id);

    Task<UserDto> CreateAsync(CreateUserDto dto);

    Task<bool> UpdateAsync(int id, UpdateUserDto dto);
    
    Task<bool> UpdateStatusAsync(int id, UpdateUserStatusDto dto);
    
    Task<bool> UpdateRoleAsync(int id, UpdateUserRoleDto dto);

    Task<bool> DeleteAsync(int id);

}