using WebApplication5.Models;

namespace WebApplication5.Repositories;

public interface IPingRepository
{
    Task<List<PingHost>> GetAllAsync();

    Task<PingHost?> GetByIdAsync(int id);

    Task AddAsync(PingHost host);

    Task DeleteAsync(PingHost host);

    Task SaveChangesAsync();
}