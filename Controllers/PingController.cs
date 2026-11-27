
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication5.DTOs;
using WebApplication5.Services;

namespace WebApplication5.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,User")]
public class PingController : ControllerBase
{
    private readonly IPingService _service;

    public PingController(IPingService service)
    {
        _service = service;
    }

    // Получить все серверы — Admin и User
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var hosts = await _service.GetAllAsync();

        var result = hosts.Select(host => new
        {
            host.Id,
            host.Name,
            host.HostAddress,
            host.IsActive,
            host.IsEnabled,
            host.LastStatus,
            host.LastResponseTimeMs,
            host.LastCheckedAt
        });

        return Ok(result);
    }

    // Получить сервер по ID — Admin и User
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var host = await _service.GetByIdAsync(id);

        if (host == null)
            return NotFound("Сервер не найден.");

        return Ok(new
        {
            host.Id,
            host.Name,
            host.HostAddress,
            host.IsActive,
            host.IsEnabled,
            host.LastStatus,
            host.LastResponseTimeMs,
            host.LastCheckedAt
        });
    }

    // Добавить сервер — только Admin
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreatePingHostDto dto)
    {
        try
        {
            await _service.AddAsync(dto.Name, dto.HostAddress);

            return Ok(new
            {
                message = "Сервер успешно добавлен."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Проверить один сервер — только Admin
    [Authorize(Roles = "Admin")]
    [HttpPost("check/{id:int}")]
    public async Task<IActionResult> Check(int id)
    {
        var host = await _service.GetByIdAsync(id);

        if (host == null)
            return NotFound("Сервер не найден.");

        if (!host.IsEnabled)
            return BadRequest("Этот хост отключён.");

        await _service.CheckHostAsync(id);

        return Ok(new
        {
            message = "Проверка завершена."
        });
    }

    // Проверить все серверы — только Admin
    
    [HttpPost("check-all")]
    public async Task<IActionResult> CheckAll(
        CancellationToken cancellationToken)
    {
        await _service.CheckAllAsync(cancellationToken);

        return Ok(new
        {
            message = "Проверка всех серверов завершена."
        });
    }

    // Включить или отключить — только Admin
    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/enabled")]
    public async Task<IActionResult> SetEnabled(
        int id,
        [FromBody] bool isEnabled)
    {
        var result = await _service.SetEnabledAsync(id, isEnabled);

        if (!result)
            return NotFound(new { message = "Сервер не найден." });

        return Ok(new
        {
            message = isEnabled
                ? "Проверка хоста включена."
                : "Проверка хоста отключена.",
            isEnabled
        });
    }

    // Удалить сервер — только Admin
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound("Сервер не найден.");

        return Ok(new
        {
            message = "Сервер удалён."
        });
    }
}
