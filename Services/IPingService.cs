using WebApplication5.Models;

namespace WebApplication5.Services;

public interface IPingService
{
    Task<List<PingHost>> GetAllAsync();

    Task<PingHost?> GetByIdAsync(int id);

    Task AddAsync(string name, string hostAddress);

    Task<bool> DeleteAsync(int id);

    Task<bool> CheckHostAsync(int id);

    Task CheckAllAsync(CancellationToken cancellationToken);

    Task<bool> SetEnabledAsync(int id, bool isEnabled);
}