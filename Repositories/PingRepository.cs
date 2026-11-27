using Microsoft.EntityFrameworkCore;
using WebApplication5.Data;
using WebApplication5.Models;

namespace WebApplication5.Repositories;

public class PingRepository : IPingRepository
{
    private readonly AddDbContext _context;

    public PingRepository(AddDbContext context)
    {
        _context = context;
    }

    public async Task<List<PingHost>> GetAllAsync()
    {
        return await _context.PingHosts
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<PingHost?> GetByIdAsync(int id)
    {
        return await _context.PingHosts
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(PingHost host)
    {
        await _context.PingHosts.AddAsync(host);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(PingHost host)
    {
        _context.PingHosts.Remove(host);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}