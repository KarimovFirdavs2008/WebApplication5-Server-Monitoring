
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication5.DTOs;
using WebApplication5.Services;

namespace WebApplication5.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,User")]
public class TelnetController : ControllerBase
{
    private readonly ITelnetService _service;

    public TelnetController(ITelnetService service)
    {
        _service = service;
    }

    // Получить все Telnet-серверы — Admin и User
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var hosts = await _service.GetAllAsync();

        return Ok(hosts.Select(host => new
        {
            host.Id,
            host.Name,
            host.HostAddress,
            host.Port,
            host.IsActive,
            host.IsEnabled,
            host.LastStatus,
            host.LastResponseTimeMs,
            host.LastCheckedAt
        }));
    }

    // Получить сервер по ID — Admin и User
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var host = await _service.GetByIdAsync(id);

        if (host == null)
            return NotFound("Telnet-сервер не найден.");

        return Ok(host);
    }

    // Добавить сервер — только Admin
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateTelnetHostDto dto)
    {
        try
        {
            await _service.AddAsync(dto);

            return Ok(new
            {
                message = "Telnet-сервер успешно добавлен."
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
    public async Task<IActionResult> Check(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _service.CheckHostAsync(
            id,
            cancellationToken
        );

        if (!result)
        {
            var host = await _service.GetByIdAsync(id);

            if (host == null)
                return NotFound("Telnet-сервер не найден.");

            return BadRequest("Автоматическое обновление отключено.");
        }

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
            message = "Проверка всех включённых Telnet-серверов завершена."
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
            return NotFound("Telnet-сервер не найден.");

        return Ok(new
        {
            message = isEnabled
                ? "Автоматическое обновление включено."
                : "Автоматическое обновление отключено."
        });
    }

    // Удалить сервер — только Admin
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound("Telnet-сервер не найден.");

        return Ok(new
        {
            message = "Telnet-сервер удалён."
        });
    }
}
