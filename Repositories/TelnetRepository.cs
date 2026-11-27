using Microsoft.EntityFrameworkCore;
using WebApplication5.Data;
using WebApplication5.Models;

namespace WebApplication5.Repositories;

public class TelnetRepository : ITelnetRepository
{
    private readonly AddDbContext _context;

    public TelnetRepository(AddDbContext context)
    {
        _context = context;
    }

    public async Task<List<TelnetHost>> GetAllAsync()
    {
        return await _context.TelnetHosts.ToListAsync();
    }

    public async Task<TelnetHost?> GetByIdAsync(int id)
    {
        return await _context.TelnetHosts.FindAsync(id);
    }

    public async Task AddAsync(TelnetHost host)
    {
        await _context.TelnetHosts.AddAsync(host);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TelnetHost host)
    {
        _context.TelnetHosts.Update(host);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(TelnetHost host)
    {
        _context.TelnetHosts.Remove(host);
        await _context.SaveChangesAsync();
    }
}