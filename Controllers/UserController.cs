using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication5.DTOs;
using WebApplication5.Models;
using WebApplication5.Repositories;
using WebApplication5.Services;

namespace WebApplication5.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
public class UserController: ControllerBase
{
    private readonly IUserService _service;
    public UserController(IUserService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _service.GetAllAsync();
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _service.GetByIdAsync(id);
        if (user == null)
            return NotFound("User not found");
        return Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserDto dto)
    {
        try
        {
            var user = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = user.Id },
                user
            );
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateUserDto dto)
    {
        try
        {
            var result = await _service.UpdateAsync(id, dto);

            if (!result)
                return NotFound("User not found.");

            return Ok("User updated successfully.");
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
    
    
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateUserStatusDto dto)
    {
        var result = await _service.UpdateStatusAsync(id, dto);

        if (!result)
            return NotFound("User not found.");

        var status = dto.IsActive ? "activated" : "deactivated";

        return Ok(new
        {
            message = $"User successfully {status}.",
            isActive = dto.IsActive
        });
    }

    
    [HttpPatch("{id}/role")]
    public async Task<IActionResult> UpdateRole(
        int id,
        UpdateUserRoleDto dto)
    {
        try
        {
            var result = await _service.UpdateRoleAsync(id, dto);

            if (!result)
                return NotFound("User not found.");

            return Ok(new
            {
                message = $"User role successfully changed to {dto.Role}.",
                role = dto.Role
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound("User not found.");

        return Ok("User deleted successfully.");
    }
}   