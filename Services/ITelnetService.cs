using WebApplication5.DTOs;
using WebApplication5.Models;

namespace WebApplication5.Services;

public interface ITelnetService
{
    Task<List<TelnetHost>> GetAllAsync();

    Task<TelnetHost?> GetByIdAsync(int id);

    Task AddAsync(CreateTelnetHostDto dto);

    Task<bool> CheckHostAsync(
        int id,
        CancellationToken cancellationToken = default
    );

    Task CheckAllAsync(
        CancellationToken cancellationToken = default
    );

    Task<bool> SetEnabledAsync(int id, bool isEnabled);

    Task<bool> DeleteAsync(int id);

    Task<TelnetCheckResultDto> CheckAsync(
        string hostAddress,
        int port,
        CancellationToken cancellationToken = default
    );
}