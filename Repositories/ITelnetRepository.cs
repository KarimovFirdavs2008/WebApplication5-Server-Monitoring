using WebApplication5.Models;

namespace WebApplication5.Repositories;

public interface ITelnetRepository
{
    Task<List<TelnetHost>> GetAllAsync();

    Task<TelnetHost?> GetByIdAsync(int id);

    Task AddAsync(TelnetHost host);

    Task UpdateAsync(TelnetHost host);

    Task DeleteAsync(TelnetHost host);
}